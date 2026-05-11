using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Cloudmersive.APIClient.NET.SharePoint.VirusScan.Api;
using Cloudmersive.APIClient.NET.SharePoint.VirusScan.Client;
using Cloudmersive.APIClient.NET.SharePoint.VirusScan.Model;

// ----- Configure these three values before running -----
const string ApiBasePath = "https://api.cloudmersive.com";
const string ApiKey      = "29f103b8-79ed-4e41-af4f-be8630bdab3a"; //YOUR_API_KEY_HERE
const string FilePath    = @"C:\temp\issue.png";
// --------------------------------------------------------

var configuration = new Configuration { BasePath = ApiBasePath };
configuration.AddApiKey("Apikey", ApiKey);

var scanApi = new ScanApi(configuration);

byte[] fileBytes = File.ReadAllBytes(FilePath);

VirusScanAdvancedResult result;
using (var memoryStream = new MemoryStream(fileBytes))
{
    result = scanApi.ScanFileAdvanced(
        inputFile: memoryStream,
        fileName: Path.GetFileName(FilePath));
}

Console.WriteLine(SerializeIndented(result));

static string SerializeIndented(object obj)
{
    if (obj == null) return "null";
    var serializer = new DataContractJsonSerializer(obj.GetType(),
        new DataContractJsonSerializerSettings
        {
            UseSimpleDictionaryFormat = true,
            EmitTypeInformation = EmitTypeInformation.Never,
        });

    using var memory = new MemoryStream();
    using (var writer = JsonReaderWriterFactory.CreateJsonWriter(memory, Encoding.UTF8, ownsStream: false, indent: true))
    {
        serializer.WriteObject(writer, obj);
    }
    return Encoding.UTF8.GetString(memory.ToArray());
}
