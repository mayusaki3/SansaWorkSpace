using System.Text.Json.Nodes;
using NUnit.Framework;
using SansaWorkSpace.AvatarProbe.CoverageGate;

namespace SansaWorkSpace.AvatarProbe.CoverageProbe.GateTests
{
    /// <summary>
    /// Contract tests for the independent evidence gate. Fixtures are synthetic,
    /// isolated from genuine Coverlet/TRX output. Real measurement scenarios
    /// must additionally verify the actual report format and threshold behavior.
    /// </summary>
    [TestFixture]
    public sealed class CoverageEvidenceTests
    {
        private const string Module = "AvatarProbe.CoverageProbe.dll";
        private const string Source = "C:/proof/MeasurementProbe.cs";
        private const string Extra = "C:/proof/Extra.cs";

        // A successful one-test TRX with an actual passing result.
        private const string ValidTrx = """
            <TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">
              <Results><UnitTestResult testId="11111111-1111-1111-1111-111111111111" testName="scenario" outcome="Passed" /></Results>
              <ResultSummary outcome="Completed"><Counters total="1" executed="1" passed="1" failed="0" error="0" aborted="0" inconclusive="0" notExecuted="0" /></ResultSummary>
            </TestRun>
            """;

        // Coverlet JSON hierarchy: module / source / class / method.
        private const string ValidCoverage = """
            {
              "AvatarProbe.CoverageProbe.dll": {
                "C:/proof/MeasurementProbe.cs": {
                  "Example.Probe": {
                    "System.Int32 Example.Probe::Choose(System.Boolean)": {
                      "Lines": { "10": 2, "11": 1 },
                      "Branches": [
                        { "Line": 10, "Offset": 1, "EndOffset": 2, "Path": 0, "Ordinal": 0, "Hits": 1 },
                        { "Line": 10, "Offset": 1, "EndOffset": 3, "Path": 1, "Ordinal": 1, "Hits": 1 }
                      ]
                    },
                    "System.Int32 Example.Probe::Independent()": {
                      "Lines": { "20": 1 },
                      "Branches": []
                    }
                  }
                }
              }
            }
            """;

        /// <summary>
        /// Invokes the future gate with one expected module, explicit complete
        /// source list and a positive exact test count. No file I/O is required.
        /// </summary>
        private static CoverageVerdict Evaluate(
            string? trx = ValidTrx, string? coverage = ValidCoverage,
            string module = Module, string[]? sources = null, int expectedTests = 1)
        {
            return CoverageEvidenceGate.Evaluate(trx, coverage, module,
                sources ?? new[] { Source }, expectedTests);
        }

        /// <summary>Returns a fresh mutable copy of the synthetic report.</summary>
        private static JsonObject Fixture() => JsonNode.Parse(ValidCoverage)!.AsObject();

        /// <summary>COV-001: complete positive control, including nonzero counts.</summary>
        [Test, Category("COV-Gate")]
        public void COV_001_CompleteEvidence()
        {
            var result = Evaluate();
            Assert.That(result.Code, Is.EqualTo(CoverageVerdictCode.Pass));
            Assert.That(result.TotalLines, Is.EqualTo(3));
            Assert.That(result.TotalBranches, Is.EqualTo(2));
            Assert.That(result.TotalMethods, Is.EqualTo(2));
            Assert.That(result.UncoveredLines, Is.Zero);
            Assert.That(result.UncoveredBranches, Is.Zero);
            Assert.That(result.UncoveredMethods, Is.Zero);
        }

        /// <summary>COV-002: exact uncovered line count, not a rounded percentage.</summary>
        [Test, Category("COV-Gate")]
        public void COV_002_UncoveredLine()
        {
            var fixture = Fixture();
            fixture[Module]![Source]!["Example.Probe"]!
                ["System.Int32 Example.Probe::Choose(System.Boolean)"]!["Lines"]!["11"] = 0;
            var result = Evaluate(coverage: fixture.ToJsonString());
            Assert.That(result.Code, Is.EqualTo(CoverageVerdictCode.IncompleteCoverage));
            Assert.That(result.UncoveredLines, Is.EqualTo(1));
            Assert.That(result.UncoveredBranches, Is.Zero);
            Assert.That(result.UncoveredMethods, Is.Zero);
        }

        /// <summary>COV-003: a missed branch must fail even with complete line coverage.</summary>
        [Test, Category("COV-Gate")]
        public void COV_003_UncoveredBranch()
        {
            var fixture = Fixture();
            fixture[Module]![Source]!["Example.Probe"]!
                ["System.Int32 Example.Probe::Choose(System.Boolean)"]!["Branches"]![1]!["Hits"] = 0;
            var result = Evaluate(coverage: fixture.ToJsonString());
            Assert.That(result.Code, Is.EqualTo(CoverageVerdictCode.IncompleteCoverage));
            Assert.That(result.UncoveredLines, Is.Zero);
            Assert.That(result.UncoveredBranches, Is.EqualTo(1));
            Assert.That(result.UncoveredMethods, Is.Zero);
        }

        /// <summary>COV-004: a method with no visited lines is unvisited.</summary>
        [Test, Category("COV-Gate")]
        public void COV_004_UncoveredMethod()
        {
            var fixture = Fixture();
            fixture[Module]![Source]!["Example.Probe"]!
                ["System.Int32 Example.Probe::Independent()"]!["Lines"]!["20"] = 0;
            var result = Evaluate(coverage: fixture.ToJsonString());
            Assert.That(result.Code, Is.EqualTo(CoverageVerdictCode.IncompleteCoverage));
            Assert.That(result.UncoveredMethods, Is.EqualTo(1));
        }

        /// <summary>COV-005: missing, empty, or malformed test evidence.</summary>
        [TestCase(null), TestCase(""), TestCase(" "), TestCase("<broken"), TestCase("<TestRun/>")]
        [Category("COV-Gate")]
        public void COV_005_InvalidTrx(string? trx)
        {
            Assert.That(Evaluate(trx: trx).Code, Is.EqualTo(CoverageVerdictCode.InvalidTestEvidence));
        }

        /// <summary>COV-005: zero or a different expected count cannot pass.</summary>
        [TestCase(0), TestCase(2), TestCase(-1)]
        [Category("COV-Gate")]
        public void COV_005_WrongExpectedCount(int expected)
        {
            Assert.That(Evaluate(expectedTests: expected).Code,
                Is.EqualTo(CoverageVerdictCode.TestCountMismatch));
        }

        /// <summary>COV-005: explicit zero runs, despite valid coverage data.</summary>
        [Test, Category("COV-Gate")]
        public void COV_005_NoTestsExecuted()
        {
            const string trx = """
                <TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">
                  <Results/>
                  <ResultSummary outcome="Completed"><Counters total="0" executed="0" passed="0" failed="0" error="0" aborted="0" inconclusive="0" notExecuted="0"/></ResultSummary>
                </TestRun>
                """;
            Assert.That(Evaluate(trx: trx).Code, Is.EqualTo(CoverageVerdictCode.TestCountMismatch));
        }

        /// <summary>COV-005: failing or skipped test results fail the evidence gate.</summary>
        [TestCase("Failed"), TestCase("NotExecuted"), TestCase("Inconclusive")]
        [Category("COV-Gate")]
        public void COV_005_NonPassingResult(string outcome)
        {
            // Counters deliberately disagree with individual outcomes.
            string trx = ValidTrx.Replace("outcome=\"Passed\"", "outcome=\"" + outcome + "\"");
            Assert.That(Evaluate(trx: trx).Code, Is.EqualTo(CoverageVerdictCode.TestNotPassed));
        }

        /// <summary>COV-005: missing, malformed or empty coverage evidence.</summary>
        [TestCase(null), TestCase(""), TestCase(" "), TestCase("{"), TestCase("null"), TestCase("{}")]
        [Category("COV-Gate")]
        public void COV_005_InvalidCoverage(string? coverage)
        {
            Assert.That(Evaluate(coverage: coverage).Code,
                Is.EqualTo(CoverageVerdictCode.InvalidCoverageEvidence));
        }

        /// <summary>COV-005: an existing source and method with no measured points is invalid.</summary>
        [Test, Category("COV-Gate")]
        public void COV_005_ZeroCoveragePoints()
        {
            var fixture = Fixture();
            var methods = fixture[Module]![Source]!["Example.Probe"]!.AsObject();
            foreach (var method in methods)
            {
                method.Value!["Lines"] = new JsonObject();
                method.Value!["Branches"] = new JsonArray();
            }
            Assert.That(Evaluate(coverage: fixture.ToJsonString()).Code,
                Is.EqualTo(CoverageVerdictCode.InvalidCoverageEvidence));
        }

        /// <summary>COV-006: exact expected module and complete source set are mandatory.</summary>
        [Test, Category("COV-Gate")]
        public void COV_006_MissingModule()
        {
            Assert.That(Evaluate(module: "Other.dll").Code,
                Is.EqualTo(CoverageVerdictCode.TargetMismatch));
        }

        [Test, Category("COV-Gate")]
        public void COV_006_MissingFile()
        {
            Assert.That(Evaluate(sources: new[] { Source, Extra }).Code,
                Is.EqualTo(CoverageVerdictCode.TargetMismatch));
        }

        [Test, Category("COV-Gate")]
        public void COV_006_UnexpectedFile()
        {
            var fixture = Fixture();
            fixture[Module]![Extra] = fixture[Module]![Source]!.DeepClone();
            Assert.That(Evaluate(coverage: fixture.ToJsonString()).Code,
                Is.EqualTo(CoverageVerdictCode.TargetMismatch));
        }

        [Test, Category("COV-Gate")]
        public void COV_006_UnexpectedModule()
        {
            var fixture = Fixture();
            fixture["Other.dll"] = fixture[Module]!.DeepClone();
            Assert.That(Evaluate(coverage: fixture.ToJsonString()).Code,
                Is.EqualTo(CoverageVerdictCode.TargetMismatch));
        }
        /// <summary>COV-005: counters and report structure must be complete and numeric.</summary>
        [TestCase("total=\"1\"", "total=\"bad\"")]
        [TestCase("total=\"1\"", "total=\"-1\"")]
        [TestCase("total=\"1\"", "")]
        [TestCase("<Results>", "<OtherResults>")]
        [Category("COV-Gate")]
        public void COV_005_InvalidCountersOrStructure(string from, string to)
        {
            Assert.That(Evaluate(trx: ValidTrx.Replace(from, to)).Code,
                Is.EqualTo(CoverageVerdictCode.InvalidTestEvidence));
        }

        /// <summary>COV-005: a normal-looking total cannot hide a nonpassing counter.</summary>
        [TestCase("executed=\"1\"", "executed=\"0\"")]
        [TestCase("passed=\"1\"", "passed=\"0\"")]
        [TestCase("failed=\"0\"", "failed=\"1\"")]
        [TestCase("error=\"0\"", "error=\"1\"")]
        [TestCase("aborted=\"0\"", "aborted=\"1\"")]
        [TestCase("inconclusive=\"0\"", "inconclusive=\"1\"")]
        [TestCase("notExecuted=\"0\"", "notExecuted=\"1\"")]
        [TestCase("outcome=\"Completed\"", "outcome=\"Failed\"")]
        [Category("COV-Gate")]
        public void COV_005_NonPassingCounters(string from, string to)
        {
            Assert.That(Evaluate(trx: ValidTrx.Replace(from, to)).Code,
                Is.EqualTo(CoverageVerdictCode.TestNotPassed));
        }

        /// <summary>COV-005: invalid nested coverage evidence cannot be treated as empty success.</summary>
        [TestCase("\"11\": 1", "\"11\": -1")]
        [TestCase("\"11\": 1", "\"11\": \"1\"")]
        [TestCase("\"11\": 1", "\"0\": 1")]
        [TestCase("\"11\": 1", "\"bad\": 1")]
        [TestCase("\"11\": 1", "\"10\": 1")]
        [TestCase("\"Branches\": []", "\"Branches\": {}")]
        [TestCase("\"Branches\": []", "\"Branches\": [{\"Line\": 20}]")]
        [TestCase("\"Branches\": []", "\"Other\": []")]
        [Category("COV-Gate")]
        public void COV_005_InvalidNestedCoverage(string from, string to)
        {
            Assert.That(Evaluate(coverage: ValidCoverage.Replace(from, to)).Code,
                Is.EqualTo(CoverageVerdictCode.InvalidCoverageEvidence));
        }

        /// <summary>COV-005: branchless aggregate cannot certify this branched target.</summary>
        [Test, Category("COV-Gate")]
        public void COV_005_NoBranchPoints()
        {
            var fixture = Fixture();
            fixture[Module]![Source]!["Example.Probe"]!
                ["System.Int32 Example.Probe::Choose(System.Boolean)"]!["Branches"] = new JsonArray();
            Assert.That(Evaluate(coverage: fixture.ToJsonString()).Code,
                Is.EqualTo(CoverageVerdictCode.InvalidCoverageEvidence));
        }

        /// <summary>COV-006: empty and duplicated expectations do not establish target identity.</summary>
        [Test, Category("COV-Gate")]
        public void COV_006_InvalidExpectedSourceSets()
        {
            Assert.That(Evaluate(sources: System.Array.Empty<string>()).Code,
                Is.EqualTo(CoverageVerdictCode.TargetMismatch));
            Assert.That(Evaluate(sources: new[] { Source, Source }).Code,
                Is.EqualTo(CoverageVerdictCode.TargetMismatch));
        }

        /// <summary>COV-006: report and inventory may differ only in slash direction.</summary>
        [Test, Category("COV-Gate")]
        public void COV_006_SlashNormalization()
        {
            Assert.That(Evaluate(sources: new[] { Source.Replace('/', '\\') }).Code,
                Is.EqualTo(CoverageVerdictCode.Pass));
        }

        /// <summary>COV-005: rootless XML is rejected by the XML reader/loader.</summary>
        [TestCase("<!-- no root -->")]
        [TestCase("<?xml version=\"1.0\"?>")]
        [Category("COV-Gate")]
        public void COV_005_RootlessTrx(string trx)
        {
            Assert.That(Evaluate(trx: trx).Code,
                Is.EqualTo(CoverageVerdictCode.InvalidTestEvidence));
        }

        /// <summary>COV-005: an expected source with no classes or methods has no measurement.</summary>
        [TestCase(false), TestCase(true)]
        [Category("COV-Gate")]
        public void COV_005_SourceHasNoPoints(bool emptyClass)
        {
            var fixture = Fixture();
            fixture[Module]![Source] = emptyClass
                ? new JsonObject { ["Example.Probe"] = new JsonObject() }
                : new JsonObject();
            Assert.That(Evaluate(coverage: fixture.ToJsonString()).Code,
                Is.EqualTo(CoverageVerdictCode.InvalidCoverageEvidence));
        }

    }
}
