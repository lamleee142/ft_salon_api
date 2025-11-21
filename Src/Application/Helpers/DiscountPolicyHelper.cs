namespace Core.Application.Helpers
{
    public static class DiscountPolicyHelper
    {
        public static int MaxBonus(double n, (double qty, double gift)[] rules)
        {
            const int scale = 10;

            int n1 = (int)(n * scale);
            var dp = Enumerable.Repeat(int.MinValue, n1 + 1).ToArray();
            dp[0] = 0;

            foreach (var (q, g) in rules)
            {
                int qInt = (int)(q * scale);
                int gInt = (int)(g * scale);

                for (int k = qInt; k <= n1; k++)
                {
                    if (dp[k - qInt] != int.MinValue)
                        dp[k] = Math.Max(dp[k], dp[k - qInt] + gInt);
                }
            }

            return dp[n1] == int.MinValue ? -1 : dp[n1] / scale;
        }
    }
}
