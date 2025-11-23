namespace Core.Domain.Types.MPos.Webhook
{
    public class MPosWebHookBaseDataDto : BaseDto
    {
        public string MerchantID { get; set; }

        public string ReqData { get; set; }
    }
}
