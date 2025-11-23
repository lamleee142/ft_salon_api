using System.Text.Json.Serialization;

namespace Core.Domain.Types.MPos.Webhook
{
    public class MPosWebhookTransactionStatusDataDto : BaseDto
    {
        [JsonPropertyName("serviceName")]
        public string ServiceName { get; set; }

        [JsonPropertyName("orderID")]
        public string OrderID { get; set; }

        [JsonPropertyName("orderId")]
        public string OrderId { get; set; }

        [JsonPropertyName("merchantId")]
        public string MerchantId { get; set; }

        [JsonPropertyName("transAmount")]
        public long TransAmount { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("transCode")]
        public string TransCode { get; set; }

        [JsonPropertyName("transDate")]
        public DateTime TransDate { get; set; }

        [JsonPropertyName("txid")]
        public string Txid { get; set; }

        [JsonPropertyName("issuerCode")]
        public string IssuerCode { get; set; }

        [JsonPropertyName("muid")]
        public string Muid { get; set; }

        [JsonPropertyName("cardHolderName")]
        public string CardHolderName { get; set; }

        [JsonPropertyName("pan")]
        public string Pan { get; set; }

        [JsonPropertyName("authCode")]
        public string AuthCode { get; set; }

        [JsonPropertyName("rrn")]
        public string Rrn { get; set; }

        [JsonPropertyName("serialNumber")]
        public string SerialNumber { get; set; }

        [JsonPropertyName("transStatus")]
        public int TransStatus { get; set; }

        [JsonPropertyName("paymentIdentifier")]
        public string PaymentIdentifier { get; set; }

        [JsonPropertyName("receiptUrl")]
        public string ReceiptUrl { get; set; }

        [JsonPropertyName("tid")]
        public string Tid { get; set; }

        [JsonPropertyName("mid")]
        public string Mid { get; set; }

        [JsonPropertyName("posId")]
        public string PosId { get; set; }

        [JsonPropertyName("qrType")]
        public string QrType { get; set; }

        [JsonPropertyName("qrId")]
        public string QrId { get; set; }

        [JsonPropertyName("udid")]
        public string Udid { get; set; }

        [JsonPropertyName("trxType")]
        public string TrxType { get; set; }

        [JsonPropertyName("batchNo")]
        public string BatchNo { get; set; }

        [JsonPropertyName("invoiceNo")]
        public string InvoiceNo { get; set; }

    }
}
