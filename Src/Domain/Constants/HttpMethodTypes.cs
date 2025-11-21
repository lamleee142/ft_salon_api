namespace Core.Domain.Constants
{
   public enum HttpMethodTypes
    {
        [Description("GET")]
        [CodeValue("GET")]
        GET = 1,

        [Description("POST")]
        [CodeValue("POST")]
        POST = 2,

        [Description("PUT")]
        [CodeValue("PUT")]
        PUT = 3,

        [Description("DELETE")]
        [CodeValue("DELETE")]
        DELETE = 4,

        //[Description("PATCH")]
        //[CodeValue("PATCH")]
        //PATCH = 5,

        //[Description("HEAD")]
        //[CodeValue("HEAD")]
        //HEAD = 6,

        //[Description("OPTIONS")]
        //[CodeValue("OPTIONS")]
        //OPTIONS = 7
    }
}
