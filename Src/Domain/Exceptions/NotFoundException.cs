namespace Core.Domain.Exceptions
{
    public class NotFoundException : BaseException
    {
        public NotFoundException(string message = "Not Found")
            : base(message)
        {
        }

        public override int HttpCodeStatus => 404;
    }
}
