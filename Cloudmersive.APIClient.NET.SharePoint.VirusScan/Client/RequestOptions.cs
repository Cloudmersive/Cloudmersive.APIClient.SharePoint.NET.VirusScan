using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client
{
    /// <summary>
    /// A container for generalized request inputs.
    /// </summary>
    public class RequestOptions
    {
        public Dictionary<string, string> PathParameters { get; set; }

        public Multimap<string, string> QueryParameters { get; set; }

        public Multimap<string, string> HeaderParameters { get; set; }

        public Dictionary<string, string> FormParameters { get; set; }

        public Multimap<string, Stream> FileParameters { get; set; }

        public List<Cookie> Cookies { get; set; }

        public string Operation { get; set; }

        public int OperationIndex { get; set; }

        public object Data { get; set; }

        public RequestOptions()
        {
            PathParameters = new Dictionary<string, string>();
            QueryParameters = new Multimap<string, string>();
            HeaderParameters = new Multimap<string, string>();
            FormParameters = new Dictionary<string, string>();
            FileParameters = new Multimap<string, Stream>();
            Cookies = new List<Cookie>();
        }
    }
}
