using System;
using System.Collections.Generic;
using NUnit.Framework;
using SansaWorkSpace.AvatarProbe.Core;

namespace SansaWorkSpace.AvatarProbe.Tests
{
    /// <summary>
    /// AV-01 generation policy tests. No Unity assets or real files are modified.
    /// The coordinator and parser are the production contracts to be implemented next.
    /// </summary>
    [TestFixture]
    [Category("AvatarProbeUnit")]
    public sealed class GenerationCoordinatorTests
    {
        private const string Output = "Assets/SansaWorkSpace/Generated/AV01";
        private const string BackupPath = @"D:\WORKPLACE\M1SH\DEV\Backups\SansaWorkSpace\AV-01-GIT-03\test";
        private const string Old = "old scene and meta";
        private const string New = "new scene and meta";

        private FakeBackend backend;
        private GenerationCoordinator coordinator;

        [SetUp]
        public void SetUp()
        {
            backend = new FakeBackend();
            coordinator = new GenerationCoordinator(backend);
        }

        /// <summary>Executes the default AV01 request with the specified regeneration mode.</summary>
        private GenerationResult Run(bool regenerate = false, string profile = "AV01")
        {
            return coordinator.Run(new GenerationRequest(profile, regenerate));
        }

        /// <summary>Checks the result and that the reported result is the same.</summary>
        private void Expect(GenerationResult result, GenerationCode code)
        {
            Assert.That(result.Code, Is.EqualTo(code));
            Assert.That(backend.Reports, Has.Count.EqualTo(1));
            Assert.That(backend.Reports[0], Is.SameAs(result));
        }

        /// <summary>Verifies there were no writes or destructive operations.</summary>
        private void ExpectNoWrites()
        {
            foreach (var operation in new[] { "backup", "generate", "commit", "rollback", "discard" })
                Assert.That(backend.Trace, Does.Not.Contain(operation));
        }

        [Test]
        [Description("GEN-U-001: create a new environment")]
        public void GEN_U_001_CreateNew()
        {
            var result = Run();
            Expect(result, GenerationCode.Success);
            Assert.That(result.OutputPath, Is.EqualTo(Output));
            Assert.That(result.BackupPath, Is.Null.Or.Empty);
            Assert.That(backend.Current, Is.EqualTo(New));
            CollectionAssert.AreEqual(new[] { "preflight", "exists", "generate", "validate", "commit", "report" }, backend.Trace);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("AV02")]
        [TestCase("../AV01")]
        [TestCase("AV01/../Other")]
        [TestCase("C:\\outside")]
        [Description("GEN-U-002: reject invalid and unregistered profiles before touching assets")]
        public void GEN_U_002_InvalidProfile(string profile)
        {
            var result = Run(profile: profile);
            Expect(result, GenerationCode.InvalidRequest);
            CollectionAssert.AreEqual(new[] { "report" }, backend.Trace);
            Assert.That(result.Error, Is.Not.Null.And.Not.Empty);
        }

        [TestCase("SDK missing")]
        [TestCase("SDK version mismatch")]
        [TestCase("sample missing")]
        [TestCase("avatar root not uniquely identified")]
        [Description("GEN-U-003: reject unmet dependencies")]
        public void GEN_U_003_PreflightFailure(string reason)
        {
            backend.Current = Old;
            backend.PreflightError = reason;
            var result = Run(true);
            Expect(result, GenerationCode.PreflightFailed);
            Assert.That(result.Error, Does.Contain(reason));
            Assert.That(backend.Current, Is.EqualTo(Old));
            ExpectNoWrites();
        }

        [Test]
        [Description("GEN-U-003: failure while inspecting output is a preflight failure")]
        public void GEN_U_003_ExistsFailure()
        {
            backend.Current = Old;
            backend.Fault = "exists";
            var result = Run(true);
            Expect(result, GenerationCode.PreflightFailed);
            Assert.That(result.Error, Does.Contain("exists"));
            Assert.That(backend.Current, Is.EqualTo(Old));
            ExpectNoWrites();
        }

        [TestCase("old scene and meta")]
        [TestCase("")]
        [TestCase("incomplete")]
        [Description("GEN-U-004: never overwrite even empty or incomplete existing output")]
        public void GEN_U_004_ExistingOutput(string existing)
        {
            backend.Current = existing;
            var result = Run();
            Expect(result, GenerationCode.AlreadyExists);
            Assert.That(backend.Current, Is.EqualTo(existing));
            ExpectNoWrites();
        }

        [Test]
        [Description("GEN-U-005: explicitly regenerate only after backup; validate before commit")]
        public void GEN_U_005_Regenerate()
        {
            backend.Current = Old;
            var result = Run(true);
            Expect(result, GenerationCode.Success);
            Assert.That(result.BackupPath, Is.EqualTo(BackupPath));
            Assert.That(backend.BackupContents, Is.EqualTo(Old));
            Assert.That(backend.Current, Is.EqualTo(New));
            CollectionAssert.AreEqual(new[] { "preflight", "exists", "backup", "generate", "validate", "commit", "report" }, backend.Trace);
        }

        [Test]
        [Description("GEN-U-006: explicit regeneration without an existing output acts as create")]
        public void GEN_U_006_RegenerateWithoutOld()
        {
            var result = Run(true);
            Expect(result, GenerationCode.Success);
            Assert.That(backend.Current, Is.EqualTo(New));
            Assert.That(result.BackupPath, Is.Null.Or.Empty);
            Assert.That(backend.Trace, Does.Not.Contain("backup"));
        }

        [Test]
        [Description("GEN-U-007: backup failure stops before staging")]
        public void GEN_U_007_BackupFailure()
        {
            backend.Current = Old;
            backend.Fault = "backup";
            var result = Run(true);
            Expect(result, GenerationCode.BackupFailed);
            Assert.That(backend.Current, Is.EqualTo(Old));
            Assert.That(result.Error, Does.Contain("backup"));
            CollectionAssert.AreEqual(new[] { "preflight", "exists", "backup", "report" }, backend.Trace);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        [Description("GEN-U-007: backup must return a usable location before generation")]
        public void GEN_U_007_MissingBackupPath(string path)
        {
            backend.Current = Old;
            backend.BackupReturn = path;
            var result = Run(true);
            Expect(result, GenerationCode.BackupFailed);
            Assert.That(result.Error, Is.Not.Null.And.Not.Empty);
            Assert.That(backend.Current, Is.EqualTo(Old));
            Assert.That(backend.Trace, Does.Not.Contain("generate"));
        }

        [TestCase(false)]
        [TestCase(true)]
        [Description("GEN-U-008: partial staging failure never commits")]
        public void GEN_U_008_GenerationFailure(bool existing)
        {
            backend.Current = existing ? Old : null;
            backend.Fault = "generate";
            var result = Run(existing);
            Expect(result, GenerationCode.GenerationFailed);
            Assert.That(backend.Current, Is.EqualTo(existing ? Old : null));
            Assert.That(backend.Staged, Is.Null);
            Assert.That(backend.Trace, Does.Not.Contain("commit"));
            Assert.That(backend.Trace, Does.Contain("discard"));
        }

        [TestCase(false)]
        [TestCase(true)]
        [Description("GEN-U-009: invalid staging never commits")]
        public void GEN_U_009_ValidationFailure(bool existing)
        {
            backend.Current = existing ? Old : null;
            backend.Fault = "validate";
            var result = Run(existing);
            Expect(result, GenerationCode.ValidationFailed);
            Assert.That(backend.Current, Is.EqualTo(existing ? Old : null));
            Assert.That(backend.Staged, Is.Null);
            Assert.That(backend.Trace, Does.Not.Contain("commit"));
            Assert.That(backend.Trace, Does.Contain("discard"));
        }

        [TestCase("generate", GenerationCode.GenerationFailed)]
        [TestCase("validate", GenerationCode.ValidationFailed)]
        [Description("GEN-U-008/009: cleanup failure retains old output and reports both errors")]
        public void GEN_U_008_009_DiscardFailure(string fault, GenerationCode code)
        {
            backend.Current = Old;
            backend.Fault = fault;
            backend.FailDiscard = true;
            var result = Run(true);
            Expect(result, code);
            Assert.That(result.Error, Does.Contain(fault).And.Contain("discard"));
            Assert.That(backend.Current, Is.EqualTo(Old));
            Assert.That(backend.BackupContents, Is.EqualTo(Old));
            Assert.That(backend.Trace, Does.Not.Contain("commit"));
        }

        [TestCase(false)]
        [TestCase(true)]
        [Description("GEN-U-010: commit failure after partial replacement triggers rollback")]
        public void GEN_U_010_CommitFailure(bool existing)
        {
            backend.Current = existing ? Old : null;
            backend.Fault = "commit";
            var result = Run(existing);
            Expect(result, GenerationCode.CommitFailed);
            Assert.That(backend.Current, Is.EqualTo(existing ? Old : null));
            Assert.That(backend.Staged, Is.Null);
            Assert.That(backend.Trace, Does.Contain("rollback"));
            Assert.That(backend.RollbackBackup, Is.EqualTo(existing ? BackupPath : null));
        }

        [Test]
        [Description("GEN-U-011: rollback failure is reported and backup remains available")]
        public void GEN_U_011_RollbackFailure()
        {
            backend.Current = Old;
            backend.Fault = "commit";
            backend.FailRollback = true;
            var result = Run(true);
            Expect(result, GenerationCode.RollbackFailed);
            Assert.That(result.BackupPath, Is.EqualTo(BackupPath));
            Assert.That(backend.BackupContents, Is.EqualTo(Old));
            Assert.That(result.Error, Does.Contain("commit").And.Contain("rollback"));
            CollectionAssert.AreEqual(new[] { "preflight", "exists", "backup", "generate", "validate", "commit", "rollback", "report" }, backend.Trace);
        }

        [TestCase("success", GenerationCode.Success)]
        [TestCase("exists", GenerationCode.AlreadyExists)]
        [TestCase("validate", GenerationCode.ValidationFailed)]
        [Description("GEN-U-012: report the same result, error and backup information")]
        public void GEN_U_012_Report(string scenario, GenerationCode expected)
        {
            backend.Current = scenario == "success" ? null : Old;
            backend.Fault = scenario == "validate" ? "validate" : null;
            var result = Run(scenario == "validate");
            Expect(result, expected);
            Assert.That(result.OutputPath, Is.EqualTo(Output));
            if (expected == GenerationCode.Success)
                Assert.That(result.Error, Is.Null.Or.Empty);
            else
                Assert.That(result.Error, Is.Not.Null.And.Not.Empty);
            if (scenario == "validate")
                Assert.That(result.BackupPath, Is.EqualTo(BackupPath));
            else
                Assert.That(result.BackupPath, Is.Null.Or.Empty);
        }

        [TestCase(false)]
        [TestCase(true)]
        [Description("GEN-U-013: both entry points normalize to the same request")]
        public void GEN_U_013_Normalize(bool regenerate)
        {
            var editor = GenerationRequestParser.FromEditor("AV01", regenerate);
            var args = regenerate
                ? new[] { "--profile", "AV01", "--regenerate" }
                : new[] { "--profile", "AV01" };
            var batch = GenerationRequestParser.FromArguments(args);
            Assert.That(batch.ProfileId, Is.EqualTo(editor.ProfileId).And.EqualTo("AV01"));
            Assert.That(batch.Regenerate, Is.EqualTo(editor.Regenerate).And.EqualTo(regenerate));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("AV02")]
        [TestCase("../AV01")]
        [Description("GEN-U-013: reject invalid editor profile requests")]
        public void GEN_U_013_BadEditorProfile(string profile)
        {
            Assert.Throws<ArgumentException>(() => GenerationRequestParser.FromEditor(profile, false));
        }

        [TestCaseSource(nameof(InvalidArguments))]
        [Description("GEN-U-013: reject missing, ambiguous and invalid batch arguments")]
        public void GEN_U_013_BadArgs(string[] args)
        {
            Assert.Throws<ArgumentException>(() => GenerationRequestParser.FromArguments(args));
        }

        /// <summary>Invalid explicit generation argument slices (excluding Unity's own arguments).</summary>
        private static IEnumerable<TestCaseData> InvalidArguments()
        {
            yield return new TestCaseData((object)new string[0]);
            yield return new TestCaseData((object)new[] { "--profile" });
            yield return new TestCaseData((object)new[] { "--regenerate" });
            yield return new TestCaseData((object)new[] { "--profile", "AV01", "--unknown" });
            yield return new TestCaseData((object)new[] { "--profile", "AV01", "--profile", "AV01" });
            yield return new TestCaseData((object)new[] { "--profile", "AV01", "--regenerate", "--regenerate" });
            yield return new TestCaseData((object)new[] { "--profile", "../AV01" });
        }

        [TestCase("output resolves outside generated root")]
        [TestCase("backup location is unsafe")]
        [TestCase("staging already in use")]
        [Description("GEN-U-014: unsafe paths or staging conflicts abort before writing")]
        public void GEN_U_014_UnsafeLocation(string reason)
        {
            backend.Current = Old;
            backend.PreflightError = reason;
            var result = Run(true);
            Expect(result, GenerationCode.PreflightFailed);
            Assert.That(result.Error, Does.Contain(reason));
            Assert.That(backend.Current, Is.EqualTo(Old));
            ExpectNoWrites();
        }

        /// <summary>
        /// In-memory environment simulator. A failed Generate/Commit deliberately
        /// leaves partial state so that cleanup and rollback obligations are observable.
        /// </summary>
        private sealed class FakeBackend : IGenerationBackend
        {
            public readonly List<string> Trace = new List<string>();
            public readonly List<GenerationResult> Reports = new List<GenerationResult>();
            public string Current, Staged, BackupContents, Fault, PreflightError, RollbackBackup;
            public bool FailRollback, FailDiscard;
            public string BackupReturn = BackupPath;

            private void At(string operation, string output)
            {
                Assert.That(output, Is.EqualTo(Output), "Backend received unexpected output path.");
                Trace.Add(operation);
            }

            private void FailIf(string operation)
            {
                if (Fault == operation)
                    throw new InvalidOperationException(operation + " injected failure");
            }

            public void Preflight(string profileId, string output)
            {
                Assert.That(profileId, Is.EqualTo("AV01"));
                At("preflight", output);
                if (PreflightError != null)
                    throw new InvalidOperationException(PreflightError);
            }

            public bool Exists(string output)
            {
                At("exists", output);
                FailIf("exists");
                return Current != null;
            }

            public string Backup(string output)
            {
                At("backup", output);
                FailIf("backup");
                BackupContents = Current;
                return BackupReturn;
            }

            public void Generate(string profileId, string output)
            {
                Assert.That(profileId, Is.EqualTo("AV01"));
                At("generate", output);
                Staged = "partial";
                FailIf("generate");
                Staged = New;
            }

            public void Validate(string output)
            {
                At("validate", output);
                Assert.That(Staged, Is.EqualTo(New));
                FailIf("validate");
            }

            public void Commit(string output)
            {
                At("commit", output);
                Current = "partially replaced";
                FailIf("commit");
                Current = Staged;
                Staged = null;
            }

            public void Rollback(string output, string backup)
            {
                At("rollback", output);
                RollbackBackup = backup;
                if (FailRollback)
                    throw new InvalidOperationException("rollback injected failure");
                Current = backup == null ? null : BackupContents;
                Staged = null;
            }

            public void DiscardStaging(string output)
            {
                At("discard", output);
                if (FailDiscard)
                    throw new InvalidOperationException("discard injected failure");
                Staged = null;
            }

            public void Report(GenerationResult result)
            {
                Trace.Add("report");
                Reports.Add(result);
            }
        }
    }
}
