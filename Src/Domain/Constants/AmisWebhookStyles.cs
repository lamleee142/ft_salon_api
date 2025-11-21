namespace Core.Domain.Constants
{
    public enum AmisWebhookStyles
    {
        [Description("CREATE")]
        [CodeValue("CREATE")]
        CREATE = 1,

        [Description("UPDATE")]
        [CodeValue("UPDATE")]
        UPDATE = 2,

        [Description("DELETE")]
        [CodeValue("DELETE")]
        DELETE = 3,

        //[Description("DELETE")]
        //[CodeValue("DELETE")]
        //DELETE = 4,
    }
}
