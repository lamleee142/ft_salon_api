namespace Core.Domain.Exceptions
{
    public class HardDeleteException : BaseException
    {
        public HardDeleteException(string message = "Cannot hard delete")
            : base(message)
        {
        }

        public override int HttpCodeStatus => 500;
    }
}
