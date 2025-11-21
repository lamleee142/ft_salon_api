namespace Core.Domain.Exceptions
{
    public class InputDataException : BaseException
    {
        public InputDataException(string message = "Input data invalid")
            : base(message)
        {
        }

        public override int HttpCodeStatus => 400;
    }
}
