namespace Core.Domain.Constants
{
    public enum CustomerDebtPeriodWorkflowStates
    {
        [Description("Chưa chốt")]
        [CodeValue("CUSTOMER_DEBT_PERIOD_UNCLOSED")]
        CUSTOMER_DEBT_PERIOD_UNCLOSED = 1,

        [Description("Đã chốt")]
        [CodeValue("CUSTOMER_DEBT_PERIOD_CLOSED")]
        CUSTOMER_DEBT_PERIOD_CLOSED = 2,
    }
}
