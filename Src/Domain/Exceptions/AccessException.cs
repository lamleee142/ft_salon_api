namespace Core.Domain.Exceptions
{
    public class AccessException : BaseException
    {
        public AccessException(string message = "Forbidden Error")
            : base(message)
        {
        }

        public override int HttpCodeStatus => 403;
    }
}
