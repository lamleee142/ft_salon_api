namespace Core.Domain.Constants
{
    public enum WalletTypes
    {
        [Description("Ví chính")]
        [CodeValue("Main")]
        Main = 1,

        [Description("Ví xu")]
        [CodeValue("Promotion")]
        Promotion = 2,
    }
}
