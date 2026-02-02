using Microsoft.AspNetCore.Mvc;
using StorageCrud.Models;
using StorageCrud.Services;

namespace StorageCrud.Controllers;

[ApiController]
[Route("api/blob")]
public class BlobController : ControllerBase
{
    private readonly BlobStorageService _service;
    public BlobController(BlobStorageService service) => _service = service;

    [HttpPost("upload")]
    public async Task<ActionResult<BlobResponse>> Upload([FromBody] BlobUploadRequest req, CancellationToken ct)
        => Ok(await _service.UploadAsync(req, ct));

    [HttpGet("{containerName?}/list")]
    public async Task<ActionResult<IEnumerable<BlobListItem>>> List([FromRoute] string? containerName, CancellationToken ct)
        => Ok(await _service.ListAsync(containerName, ct));

    [HttpGet("{containerName?}/download/{blobName}")]
    public async Task<ActionResult<BlobDownloadResponse>> Download([FromRoute] string? containerName, [FromRoute] string blobName, CancellationToken ct)
        => Ok(await _service.DownloadAsync(containerName, blobName, ct));

    [HttpDelete("{containerName?}/{blobName}")]
    public async Task<ActionResult> Delete([FromRoute] string? containerName, [FromRoute] string blobName, CancellationToken ct)
        => (await _service.DeleteAsync(containerName, blobName, ct)) ? NoContent() : NotFound();
}