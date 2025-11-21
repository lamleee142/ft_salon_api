namespace Core.Domain.Exceptions
{
    public class DonotHandleException : BaseException
    {
        public DonotHandleException(string message = "Don't handle")
            : base(message)
        {
        }

        public override int HttpCodeStatus => 422;
    }
}
