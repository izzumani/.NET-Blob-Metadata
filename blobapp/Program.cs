using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

string connectionString="DefaultEndpointsProtocol=https;AccountName=demostorageaccount123;AccountKey=your_account_key;EndpointSuffix=core.windows.net";

BlobServiceClient blobServiceClient=new BlobServiceClient(connectionString);

string containerName="scripts";
string blobName="01.sql";

BlobContainerClient blobContainerClient=blobServiceClient.GetBlobContainerClient(containerName);

IDictionary<string,string> blobMetaData=
  new Dictionary<string,string>();

  blobMetaData.Add("Department","Human Resources");

BlobClient blobClient=blobContainerClient.GetBlobClient(blobName);

await blobClient.SetMetadataAsync(blobMetaData);

BlobProperties blobProperties=await blobClient.GetPropertiesAsync();

foreach(var metaData in blobProperties.Metadata)
{
    Console.WriteLine($"Key - {metaData.Key}");
    Console.WriteLine($"Value - {metaData.Value}");
}


