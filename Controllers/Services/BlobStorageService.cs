using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using StorageCrud.Models;

namespace StorageCrud.Services;

public class BlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _defaultContainer;

    public BlobStorageService(BlobServiceClient blobServiceClient, IConfiguration config)
    {
        _blobServiceClient = blobServiceClient;
        _defaultContainer = config["AzureStorage:Blob:DefaultContainer"] ?? "files";
    }

    private BlobContainerClient GetContainer(string? name)
    {
        var containerName = string.IsNullOrWhiteSpace(name) ? _defaultContainer : name!;
        var container = _blobServiceClient.GetBlobContainerClient(containerName);
        container.CreateIfNotExists(PublicAccessType.None);
        return container;
    }

    public async Task<BlobResponse> UploadAsync(BlobUploadRequest req, CancellationToken ct)
    {
        var container = GetContainer(req.ContainerName);
        var blob = container.GetBlobClient(req.BlobName);

        var bytes = Convert.FromBase64String(req.Base64Content);
        using var ms = new MemoryStream(bytes);

        var headers = new BlobHttpHeaders();
        if (!string.IsNullOrWhiteSpace(req.ContentType))
            headers.ContentType = req.ContentType;

        var result = await blob.UploadAsync(ms, new BlobUploadOptions { HttpHeaders = headers }, ct);
        var props = await blob.GetPropertiesAsync(cancellationToken: ct);

        return new BlobResponse(container.Name, req.BlobName, props.Value.ContentLength, props.Value.ContentType, props.Value.ETag.ToString());
    }

    public async Task<BlobDownloadResponse> DownloadAsync(string? containerName, string blobName, CancellationToken ct)
    {
        var container = GetContainer(containerName);
        var blob = container.GetBlobClient(blobName);
        var resp = await blob.DownloadContentAsync(ct);
        var content = Convert.ToBase64String(resp.Value.Content.ToArray());
        return new BlobDownloadResponse(blobName, content, resp.Value.Details.ContentType);
    }

    public async Task<IEnumerable<BlobListItem>> ListAsync(string? containerName, CancellationToken ct)
    {
        var container = GetContainer(containerName);
        var list = new List<BlobListItem>();
        await foreach (var item in container.GetBlobsAsync(cancellationToken: ct))
        {
            list.Add(new BlobListItem(item.Name, item.Properties.ContentLength, item.Properties.LastModified));
        }
        return list;
    }

    public async Task<bool> DeleteAsync(string? containerName, string blobName, CancellationToken ct)
    {
        var container = GetContainer(containerName);
        var blob = container.GetBlobClient(blobName);
        var resp = await blob.DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots, cancellationToken: ct);
        return resp.Value;
    }
}
