namespace Core.Application.Helpers
{
    public static class NumberHelper
    {
        public static decimal RoundUpTo(this decimal value, decimal roundTo)
        {
            if (roundTo <= 0) throw new ArgumentException("roundTo must be > 0", nameof(roundTo));

            return Math.Ceiling(value / roundTo) * roundTo;
        }

        public static decimal RoundToNearest(this decimal value, decimal roundTo)
        {
            if (roundTo <= 0) throw new ArgumentException("roundTo must be > 0", nameof(roundTo));

            return Math.Round(value / roundTo, MidpointRounding.AwayFromZero) * roundTo;
        }
    }
}
