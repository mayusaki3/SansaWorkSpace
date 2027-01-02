using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

namespace SansaWorkSpace.AvatarProbe.CoverageGate
{
    /// <summary>Failure categories distinguish missing evidence from real uncovered code.</summary>
    public enum CoverageVerdictCode
    {
        Pass,
        IncompleteCoverage,
        InvalidTestEvidence,
        TestCountMismatch,
        TestNotPassed,
        InvalidCoverageEvidence,
        TargetMismatch
    }

    /// <summary>Exact integer coverage counts; zero counts on evidence rejection are not coverage results.</summary>
    public sealed record CoverageVerdict(
        CoverageVerdictCode Code,
        int TotalLines = 0,
        int TotalBranches = 0,
        int TotalMethods = 0,
        int UncoveredLines = 0,
        int UncoveredBranches = 0,
        int UncoveredMethods = 0);

    /// <summary>
    /// Fail-closed evidence validation for a single expected .NET assembly.
    /// This does not run tests, inspect binaries, or trust rounded percentages.
    /// The caller must supply an independently determined source list and test count,
    /// and must separately check process exit/threshold and fresh report provenance.
    /// </summary>
    public static class CoverageEvidenceGate
    {
        private static readonly XNamespace TrxNamespace =
            "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";

        /// <summary>
        /// Validates exact TRX test count/results and native Coverlet JSON.
        /// </summary>
        /// <param name="trxXml">TRX contents, or null if missing.</param>
        /// <param name="coverageJson">Unmerged Coverlet JSON contents, or null if missing.</param>
        /// <param name="expectedModule">Exact assembly filename (including extension).</param>
        /// <param name="expectedSources">Complete source path set from the intended compilation.
        /// Slash direction is normalized; spelling and case must otherwise match.</param>
        /// <param name="expectedTests">Exact positive number of selected tests.</param>
        /// <returns>A failure category or complete integer coverage counts.</returns>
        public static CoverageVerdict Evaluate(
            string? trxXml, string? coverageJson, string expectedModule,
            string[] expectedSources, int expectedTests)
        {
            var testCode = CheckTests(trxXml, expectedTests);
            if (testCode != CoverageVerdictCode.Pass)
                return new CoverageVerdict(testCode);

            return CheckCoverage(coverageJson, expectedModule, expectedSources);
        }

        /// <summary>Checks counters and individual outcomes; rejects incomplete or invalid TRX.</summary>
        private static CoverageVerdictCode CheckTests(string? xml, int expected)
        {
            if (expected <= 0)
                return CoverageVerdictCode.TestCountMismatch;
            if (string.IsNullOrWhiteSpace(xml))
                return CoverageVerdictCode.InvalidTestEvidence;

            try
            {
                // Disallow external entities and DTDs in supplied evidence.
                using var input = new StringReader(xml);
                using var reader = XmlReader.Create(input, new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null
                });
                // Load rejects a rootless XML document before returning; the
                // exception is handled as invalid test evidence below.
                var root = XDocument.Load(reader).Root!;
                if (root.Name != TrxNamespace + "TestRun")
                    return CoverageVerdictCode.InvalidTestEvidence;

                var results = root.Elements(TrxNamespace + "Results").Single();
                var summary = root.Elements(TrxNamespace + "ResultSummary").Single();
                var counters = summary.Elements(TrxNamespace + "Counters").Single();

                int total = Counter(counters, "total");
                int executed = Counter(counters, "executed");
                int passed = Counter(counters, "passed");
                int failed = Counter(counters, "failed");
                int error = Counter(counters, "error");
                int aborted = Counter(counters, "aborted");
                int inconclusive = Counter(counters, "inconclusive");
                int notExecuted = Counter(counters, "notExecuted");

                var individual = results.Elements(TrxNamespace + "UnitTestResult").ToArray();
                if (total != expected || individual.Length != expected)
                    return CoverageVerdictCode.TestCountMismatch;

                string? outcome = (string?)summary.Attribute("outcome");
                if (executed != expected || passed != expected || failed != 0 ||
                    error != 0 || aborted != 0 || inconclusive != 0 || notExecuted != 0 ||
                    (outcome != "Completed" && outcome != "Passed") ||
                    individual.Any(result => (string?)result.Attribute("outcome") != "Passed"))
                    return CoverageVerdictCode.TestNotPassed;

                return CoverageVerdictCode.Pass;
            }
            catch (Exception ex) when (ex is XmlException or InvalidOperationException or FormatException)
            {
                return CoverageVerdictCode.InvalidTestEvidence;
            }
        }

        /// <summary>Reads a mandatory nonnegative numeric TRX counter without rounding.</summary>
        private static int Counter(XElement counters, string name)
        {
            if (!int.TryParse((string?)counters.Attribute(name), NumberStyles.None,
                CultureInfo.InvariantCulture, out int count))
                throw new FormatException("Invalid TRX counter: " + name);
            return count;
        }

        /// <summary>
        /// Checks complete assembly and source identity, then measures line,
        /// branch and method hits. Missing measurement points fail closed.
        /// </summary>
        private static CoverageVerdict CheckCoverage(
            string? json, string expectedModule, string[] expectedSources)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new CoverageVerdict(CoverageVerdictCode.InvalidCoverageEvidence);

            try
            {
                using var document = JsonDocument.Parse(json);
                var modules = ObjectMembers(document.RootElement);
                if (modules.Count == 0)
                    return new CoverageVerdict(CoverageVerdictCode.InvalidCoverageEvidence);

                if (modules.Count != 1 || !modules.TryGetValue(expectedModule, out var module))
                    return new CoverageVerdict(CoverageVerdictCode.TargetMismatch);

                var sources = ObjectMembers(module);
                var expectedSet = new HashSet<string>(
                    expectedSources.Select(NormalizePath), StringComparer.Ordinal);
                var measuredSet = new HashSet<string>(
                    sources.Keys.Select(NormalizePath), StringComparer.Ordinal);
                if (expectedSet.Count == 0 || expectedSet.Count != expectedSources.Length ||
                    measuredSet.Count != sources.Count || !expectedSet.SetEquals(measuredSet))
                    return new CoverageVerdict(CoverageVerdictCode.TargetMismatch);

                int totalLines = 0, totalBranches = 0, totalMethods = 0;
                int uncoveredLines = 0, uncoveredBranches = 0, uncoveredMethods = 0;

                checked
                {
                    foreach (var source in sources.Values)
                    {
                        // Count each source line once per file even when several
                        // method sequence points map to the same source line.
                        var fileLines = new Dictionary<int, bool>();
                        foreach (var type in ObjectMembers(source).Values)
                        {
                            foreach (var method in ObjectMembers(type).Values)
                            {
                                var members = ObjectMembers(method);
                                var lines = ObjectMembers(members["Lines"]);
                                if (lines.Count == 0)
                                    throw new FormatException("Method has no line points.");

                                bool visitedMethod = false;
                                foreach (var line in lines)
                                {
                                    if (!int.TryParse(line.Key, NumberStyles.None,
                                        CultureInfo.InvariantCulture, out int number) || number <= 0)
                                        throw new FormatException("Invalid source line.");
                                    bool visited = ReadHit(line.Value);
                                    visitedMethod |= visited;
                                    fileLines.TryGetValue(number, out bool previous);
                                    fileLines[number] = previous || visited;
                                }

                                totalMethods++;
                                if (!visitedMethod)
                                    uncoveredMethods++;

                                // Branch points are separate IL outcomes, not
                                // inferred from a visited source line.
                                foreach (var branch in members["Branches"].EnumerateArray())
                                {
                                    var point = ObjectMembers(branch);
                                    totalBranches++;
                                    if (!ReadHit(point["Hits"]))
                                        uncoveredBranches++;
                                }
                            }
                        }

                        if (fileLines.Count == 0)
                            throw new FormatException("Source has no line points.");
                        totalLines += fileLines.Count;
                        uncoveredLines += fileLines.Values.Count(visited => !visited);
                    }
                }

                // A nonempty exact source set and the per-source/per-method
                // line checks above guarantee positive line and method totals.
                // The approved targets contain branches, but the preceding
                // checks do not guarantee any branch points were reported.
                if (totalBranches == 0)
                    return new CoverageVerdict(CoverageVerdictCode.InvalidCoverageEvidence);

                var code = uncoveredLines == 0 && uncoveredBranches == 0 && uncoveredMethods == 0
                    ? CoverageVerdictCode.Pass
                    : CoverageVerdictCode.IncompleteCoverage;

                return new CoverageVerdict(code, totalLines, totalBranches, totalMethods,
                    uncoveredLines, uncoveredBranches, uncoveredMethods);
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException
                or KeyNotFoundException or ArgumentException or FormatException or OverflowException)
            {
                return new CoverageVerdict(CoverageVerdictCode.InvalidCoverageEvidence);
            }
        }

        /// <summary>Require a JSON object and reject duplicate member names.</summary>
        private static Dictionary<string, JsonElement> ObjectMembers(JsonElement value) =>
            value.EnumerateObject().ToDictionary(property => property.Name,
                property => property.Value, StringComparer.Ordinal);

        /// <summary>Reads a nonnegative integer hit count as visited/unvisited.</summary>
        private static bool ReadHit(JsonElement value)
        {
            int hits = value.GetInt32();
            if (hits < 0)
                throw new FormatException("Negative visit count.");
            return hits > 0;
        }

        /// <summary>Normalizes path separators without guessing source identity.</summary>
        private static string NormalizePath(string path) => path.Replace('\\', '/');
    }
}
