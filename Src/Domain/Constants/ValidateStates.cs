namespace Core.Domain.Constants
{
    public enum ValidateStates
    {
        Draft = 1,

        Processing = 2,

        Confirmed = 3,

        Completed = 4,

        Cancelled = -1,
    }
}
