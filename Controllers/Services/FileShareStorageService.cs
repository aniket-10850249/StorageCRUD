using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using StorageCrud.Models;

namespace StorageCrudApi.Services;

public class FileShareStorageService
{
    private readonly ShareServiceClient _shareServiceClient;
    private readonly string _defaultShare;
    private readonly string _defaultDirectory;

    public FileShareStorageService(ShareServiceClient shareServiceClient, IConfiguration config)
    {
        _shareServiceClient = shareServiceClient;
        _defaultShare = config["AzureStorage:FileShare:DefaultShare"] ?? "documents";
        _defaultDirectory = config["AzureStorage:FileShare:DefaultDirectory"] ?? "inbox";
    }

    private (ShareClient share, ShareDirectoryClient dir) GetShareAndDir(string? shareName, string? dirName)
    {
        var sName = string.IsNullOrWhiteSpace(shareName) ? _defaultShare : shareName!;
        var dName = string.IsNullOrWhiteSpace(dirName) ? _defaultDirectory : dirName!;
        var share = _shareServiceClient.GetShareClient(sName);
        share.CreateIfNotExists();
        var dir = share.GetDirectoryClient(dName);
        dir.CreateIfNotExists();
        return (share, dir);
    }

    public async Task<FileItemResponse> UploadAsync(FileUploadRequest req, CancellationToken ct)
    {
        var (_, dir) = GetShareAndDir(req.ShareName, req.DirectoryName);
        var file = dir.GetFileClient(req.FileName);
        var bytes = Convert.FromBase64String(req.Base64Content);

        await file.CreateAsync(bytes.Length, cancellationToken: ct);
        using (var ms = new MemoryStream(bytes))
        {
            await file.UploadRangeAsync(
                ShareFileRangeWriteType.Update,
                new Azure.HttpRange(0, bytes.Length),
                ms,
                cancellationToken: ct);
        }
        var props = await file.GetPropertiesAsync(ct);
        return new FileItemResponse(req.FileName, props.Value.ContentLength, props.Value.LastModified);
    }

    public async Task<FileDownloadResponse> DownloadAsync(string? shareName, string? dirName, string fileName, CancellationToken ct)
    {
        var (_, dir) = GetShareAndDir(shareName, dirName);
        var file = dir.GetFileClient(fileName);
        var resp = await file.DownloadAsync(cancellationToken:ct);
        using var ms = new MemoryStream();
        
        await resp.Value.Content.CopyToAsync(ms, ct);
        var base64 = Convert.ToBase64String(ms.ToArray());
        var contentType = resp.Value.ContentType;
        return new FileDownloadResponse(fileName, base64, contentType);
    }

    public async Task<IEnumerable<FileItemResponse>> ListAsync(string? shareName, string? dirName, CancellationToken ct)
    {
        var (_, dir) = GetShareAndDir(shareName, dirName);
        var results = new List<FileItemResponse>();
        await foreach (var item in dir.GetFilesAndDirectoriesAsync(cancellationToken: ct))
        {
            if (!item.IsDirectory)
            {
                results.Add(new FileItemResponse(item.Name, item.FileSize, item.Properties.LastModified));
            }
        }
        return results;
    }

    public async Task<bool> DeleteAsync(string? shareName, string? dirName, string fileName, CancellationToken ct)
    {
        var (_, dir) = GetShareAndDir(shareName, dirName);
        var file = dir.GetFileClient(fileName);
        var resp = await file.DeleteIfExistsAsync(cancellationToken: ct);
        return resp.Value;
    }
}
