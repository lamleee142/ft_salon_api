namespace Core.Domain.Exceptions
{
    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException(string message = "Token invalid")
            : base(message)
        {
        }

        public override int HttpCodeStatus => 401;
    }
}
