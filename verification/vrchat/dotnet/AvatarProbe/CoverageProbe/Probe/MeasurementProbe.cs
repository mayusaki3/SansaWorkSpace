namespace SansaWorkSpace.AvatarProbe.CoverageProbe
{
    /// <summary>
    /// A deliberately small coverage calibration target, never used by the
    /// production AvatarProbe. Preserve the separate and single-line branches.
    /// </summary>
    public static class MeasurementProbe
    {
        /// <summary>
        /// Returns 11 or 22 on different source lines.
        /// </summary>
        /// <param name="flag">Selects which return line is executed.</param>
        /// <returns>The selected distinct value.</returns>
        public static int MultiLine(bool flag)
        {
            if (flag)
                return 11;
            return 22;
        }

        /// <summary>
        /// Returns 33 or 44 on one source line to distinguish branch coverage
        /// from line coverage. Do not split this expression across lines.
        /// </summary>
        /// <param name="flag">Selects the conditional expression outcome.</param>
        /// <returns>The selected distinct value.</returns>
        public static int SingleLine(bool flag) => flag ? 33 : 44;

        /// <summary>Independent branch-free method used to test method coverage.</summary>
        /// <returns>The fixed value 55.</returns>
        public static int Independent() => 55;
    }
}
