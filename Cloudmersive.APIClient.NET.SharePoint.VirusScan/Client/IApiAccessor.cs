namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client
{
    /// <summary>
    /// Represents configuration aspects required to interact with the API endpoints.
    /// </summary>
    public interface IApiAccessor
    {
        IReadableConfiguration Configuration { get; set; }

        string GetBasePath();

        ExceptionFactory ExceptionFactory { get; set; }
    }
}
