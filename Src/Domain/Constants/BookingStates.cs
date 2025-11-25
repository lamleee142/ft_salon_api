namespace Core.Domain.Constants
{
    public enum BookingStates
    {
        [Description("Đã xác nhận")]
        [CodeValue("Confirmed")]
        Confirmed = 1,

        [Description("Đã check-in")]
        [CodeValue("CheckedIn")]
        CheckedIn = 2,

        [Description("Đang thực hiện")]
        [CodeValue("InProgress")]
        InProgress = 3,

        [Description("Không đến")]
        [CodeValue("NoShow")]
        NoShow = 4,

        [Description("Chờ thanh toán")]
        [CodeValue("WaitingForPayment")]
        WaitingForPayment = 5,

        [Description("Hoàn thành")]
        [CodeValue("Completed")]
        Completed = 6,

        [Description("Đã hủy")]
        [CodeValue("Cancelled")]
        Cancelled = 7,
    }
}