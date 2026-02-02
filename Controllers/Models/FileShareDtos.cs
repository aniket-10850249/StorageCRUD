namespace StorageCrud.Models;

public record FileUploadRequest(
    string? ShareName,
    string? DirectoryName,
    string FileName,
    string Base64Content,
    string? ContentType
);

public record FileItemResponse(
    string FileName,
    long? Size,
    DateTimeOffset? LastModified
);

public record FileDownloadResponse(
    string FileName,
    string Base64Content,
    string? ContentType
);
