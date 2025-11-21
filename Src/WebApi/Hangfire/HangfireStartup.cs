namespace Core.WebApi.Hangfire
{
    public class HangfireStartup : HangfireBaseStartup
    {
        public IBackgroundJobClient BackgroundJobClient { get; set; }

        public override async Task Setup()
        {
            await Task.CompletedTask;
        }
    }
}
