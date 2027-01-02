using NUnit.Framework;
using SansaWorkSpace.AvatarProbe.CoverageProbe;

namespace SansaWorkSpace.AvatarProbe.CoverageProbe.Tests
{
    /// <summary>
    /// Independent measurement scenarios, not AvatarProbe production tests.
    /// Run exactly one category per coverage report; negative scenarios must not
    /// fail their assertions. The coverage threshold, not NUnit, must reject them.
    /// </summary>
    [TestFixture]
    public sealed class ProbeScenarioTests
    {
        /// <summary>COV-001 exercises every method and both outcomes of each condition.</summary>
        [Test, Category("COV-001")]
        public void COV_001_FullCoverage()
        {
            Assert.That(MeasurementProbe.MultiLine(true), Is.EqualTo(11));
            Assert.That(MeasurementProbe.MultiLine(false), Is.EqualTo(22));
            Assert.That(MeasurementProbe.SingleLine(true), Is.EqualTo(33));
            Assert.That(MeasurementProbe.SingleLine(false), Is.EqualTo(44));
            Assert.That(MeasurementProbe.Independent(), Is.EqualTo(55));
        }

        /// <summary>COV-002 leaves a separate return line in MultiLine unvisited.</summary>
        [Test, Category("COV-002")]
        public void COV_002_MissingLine()
        {
            Assert.That(MeasurementProbe.MultiLine(true), Is.EqualTo(11));
            Assert.That(MeasurementProbe.SingleLine(true), Is.EqualTo(33));
            Assert.That(MeasurementProbe.SingleLine(false), Is.EqualTo(44));
            Assert.That(MeasurementProbe.Independent(), Is.EqualTo(55));
        }

        /// <summary>
        /// COV-003 leaves one outcome of the single-line condition unvisited.
        /// Debug/PDB coverage should retain full line and method coverage.
        /// </summary>
        [Test, Category("COV-003")]
        public void COV_003_MissingBranch()
        {
            Assert.That(MeasurementProbe.MultiLine(true), Is.EqualTo(11));
            Assert.That(MeasurementProbe.MultiLine(false), Is.EqualTo(22));
            Assert.That(MeasurementProbe.SingleLine(true), Is.EqualTo(33));
            Assert.That(MeasurementProbe.Independent(), Is.EqualTo(55));
        }

        /// <summary>COV-004 does not call the independent branch-free method.</summary>
        [Test, Category("COV-004")]
        public void COV_004_MissingMethod()
        {
            Assert.That(MeasurementProbe.MultiLine(true), Is.EqualTo(11));
            Assert.That(MeasurementProbe.MultiLine(false), Is.EqualTo(22));
            Assert.That(MeasurementProbe.SingleLine(true), Is.EqualTo(33));
            Assert.That(MeasurementProbe.SingleLine(false), Is.EqualTo(44));
        }
    }
}
