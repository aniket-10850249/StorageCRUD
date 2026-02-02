using Azure;
using Azure.Data.Tables;
using StorageCrud.Models;

namespace StorageCrudApi.Services;

public class TableStorageService
{
    private readonly TableServiceClient _tableServiceClient;
    private readonly string _defaultTable;

    public TableStorageService(TableServiceClient tableServiceClient, IConfiguration config)
    {
        _tableServiceClient = tableServiceClient;
        _defaultTable = config["AzureStorage:Table:DefaultTable"] ?? "Customers";
    }

    private TableClient GetTable(string? tableName)
    {
        var name = string.IsNullOrWhiteSpace(tableName) ? _defaultTable : tableName!;
        var client = _tableServiceClient.GetTableClient(name);
        client.CreateIfNotExists();
        return client;
    }

    public async Task UpsertAsync(UpsertCustomerRequest req, CancellationToken ct)
    {
        var table = GetTable(req.TableName);
        var entity = new CustomerEntity
        {
            PartitionKey = req.PartitionKey,
            RowKey = req.RowKey,
            Name = req.Name,
            Email = req.Email
        };
        await table.UpsertEntityAsync(entity, TableUpdateMode.Merge, ct);
    }

    public async Task<CustomerEntity?> GetAsync(string? tableName, string partitionKey, string rowKey, CancellationToken ct)
    {
        var table = GetTable(tableName);
        try
        {
            var resp = await table.GetEntityAsync<CustomerEntity>(partitionKey, rowKey, cancellationToken: ct);
            return resp.Value;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return null;
        }
    }

    public IEnumerable<CustomerEntity> Query(string? tableName, string? partitionKey = null, string? emailContains = null)
    {
        var table = GetTable(tableName);
        var filter = TableClient.CreateQueryFilter($"true");
        if (!string.IsNullOrWhiteSpace(partitionKey))
        {
            var partFilter = TableClient.CreateQueryFilter<CustomerEntity>(e => e.PartitionKey == partitionKey);
            filter = $"({filter}) and ({partFilter})";
        }
        if (!string.IsNullOrWhiteSpace(emailContains))
        {
            var likeFilter = $"substringof('{emailContains.Replace("'", "''")}', Email)";
            filter = $"({filter}) and ({likeFilter})";
        }
        return table.Query<CustomerEntity>(filter: filter);
    }

    public async Task<bool> DeleteAsync(string? tableName, string partitionKey, string rowKey, ETag? etag, CancellationToken ct)
    {
        var table = GetTable(tableName);
        try
        {
            await table.DeleteEntityAsync(partitionKey, rowKey, etag ?? ETag.All, ct);
            return true;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return false;
        }
    }
}
