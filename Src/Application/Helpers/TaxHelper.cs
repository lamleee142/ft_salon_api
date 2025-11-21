namespace Core.Application.Helpers
{
    public static class TaxHelper
    {
        public static decimal CalculateTax(decimal amount, decimal taxRate)
        {
            if (amount < 0 || taxRate < 0 || taxRate > 100)
            {
                throw new ArgumentException("Amount and tax rate must be non-negative.");
            }

            return amount * taxRate / 100;
        }

        public static decimal CalculateTotalWithTax(decimal amount, decimal taxRate)
        {
            var tax = CalculateTax(amount, taxRate);
            return amount + tax;
        }
    }
}
