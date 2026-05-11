using System;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client
{
    /// <summary>
    /// A delegate to ExceptionFactory method.
    /// </summary>
    public delegate Exception ExceptionFactory(string methodName, IApiResponse response);
}
