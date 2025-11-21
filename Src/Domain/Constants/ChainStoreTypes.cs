namespace Core.Domain.Constants
{
    public enum ChainStoreTypes
    {
        [Description("Chuỗi tập trung")]
        [CodeValue("CentralizedChain")]
        Centralized_Chain = 1,

        [Description("Chuỗi phi tập trung")]
        [CodeValue("DecentralizedChain")]
        Decentralized_Chain = 2,
    }
}
