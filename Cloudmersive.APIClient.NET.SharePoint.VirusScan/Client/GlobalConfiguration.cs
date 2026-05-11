using System.Collections.Generic;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client
{
    /// <summary>
    /// A singleton configuration usable for any API at runtime.
    /// </summary>
    public partial class GlobalConfiguration : Configuration
    {
        private static readonly object GlobalConfigSync = new object();
        private static IReadableConfiguration _globalConfiguration;

        private GlobalConfiguration()
        {
        }

        public GlobalConfiguration(IDictionary<string, string> defaultHeader, IDictionary<string, string> apiKey, IDictionary<string, string> apiKeyPrefix, string basePath = "http://localhost:3000/api") : base(defaultHeader, apiKey, apiKeyPrefix, basePath)
        {
        }

        public static IReadableConfiguration Instance
        {
            get
            {
                if (_globalConfiguration == null)
                {
                    lock (GlobalConfigSync)
                    {
                        if (_globalConfiguration == null)
                        {
                            _globalConfiguration = new GlobalConfiguration();
                        }
                    }
                }
                return _globalConfiguration;
            }
            set
            {
                lock (GlobalConfigSync)
                {
                    _globalConfiguration = value;
                }
            }
        }
    }
}
