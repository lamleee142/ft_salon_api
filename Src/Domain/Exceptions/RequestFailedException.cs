namespace Core.Domain.Exceptions
{
    public class RequestFailedException : BaseException
    {
        public RequestFailedException()
            : base("Request failed, not result or result is invaild", 500)
        {
        }

        public RequestFailedException(string message, int httpCodeStatus = 500)
            : base(message, httpCodeStatus)
        {
        }
    }
}
