namespace StorageCrud.Models;

public record BlobUploadRequest(
    string? ContainerName,
    string BlobName,
    string Base64Content,
    string? ContentType
);

public record BlobResponse(
    string ContainerName,
    string BlobName,
    long? Size,
    string? ContentType,
    string? ETag
);

public record BlobListItem(
    string BlobName,
    long? Size,
    DateTimeOffset? LastModified
);

public record BlobDownloadResponse(
    string BlobName,
    string Base64Content,
    string? ContentType
);
