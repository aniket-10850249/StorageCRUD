using Azure;
using Azure.Data.Tables;

namespace StorageCrud.Models;

public class CustomerEntity : ITableEntity
{
    public string PartitionKey { get; set; } = default!;
    public string RowKey { get; set; } = default!;
    public string? Name { get; set; }
    public string? Email { get; set; }
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
}

public record UpsertCustomerRequest(
    string? TableName,
    string PartitionKey,
    string RowKey,
    string? Name,
    string? Email
);
