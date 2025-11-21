using Microsoft.Extensions.Primitives;

namespace Core.Application.Helpers
{
    public static class TimezoneHelper
    {
        //public static int GetTimezone(HttpContext? httpContext, RequestTypes requestType)
        //{
        //    if (httpContext == null)
        //        return 420;

        //    StringValues timezoneString = string.Empty;

        //    switch (requestType)
        //    {
        //        case RequestTypes.Header:
        //            if (httpContext.Request.Headers.TryGetValue("timezone", out timezoneString))
        //            {
        //                if (int.TryParse(timezoneString.ToString(), out int timezoneOffset))
        //                    return timezoneOffset;
        //            }

        //            break;

        //        case RequestTypes.Query:
        //            if (httpContext.Request.Query.TryGetValue("timezone", out timezoneString))
        //            {
        //                if (int.TryParse(timezoneString.ToString(), out int timezoneOffset))
        //                    return timezoneOffset;
        //            }

        //            break;
        //    }

        //    return 420;
        //}
    }
}
