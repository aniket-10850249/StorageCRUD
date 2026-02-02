using Azure.Storage.Queues;
using StorageCrud.Models;

namespace StorageCrudApi.Services;

public class QueueStorageService
{
    private readonly QueueServiceClient _queueServiceClient;
    private readonly string _defaultQueue;

    public QueueStorageService(QueueServiceClient queueServiceClient, IConfiguration config)
    {
        _queueServiceClient = queueServiceClient;
        _defaultQueue = config["AzureStorage:Queue:DefaultQueue"] ?? "tasks";
    }

    private QueueClient GetQueue(string? name)
    {
        var queueName = string.IsNullOrWhiteSpace(name) ? _defaultQueue : name!;
        var queue = _queueServiceClient.GetQueueClient(queueName);
        queue.CreateIfNotExists();
        return queue;
    }

    public async Task<string> SendMessageAsync(QueueSendRequest req, CancellationToken ct)
    {
        var queue = GetQueue(req.QueueName);
        var resp = await queue.SendMessageAsync(req.MessageText, cancellationToken: ct);
        return resp.Value.MessageId;
    }

    public async Task<IEnumerable<QueueMessageResponse>> PeekAsync(string? queueName, int maxMessages, CancellationToken ct)
    {
        var queue = GetQueue(queueName);
        var resp = await queue.PeekMessagesAsync(maxMessages, ct);
        return resp.Value.Select(m => new QueueMessageResponse(
            m.MessageId, m.Body.ToString(), m.InsertedOn, m.ExpiresOn,Convert.ToInt16(m.DequeueCount)));
    }

    public async Task<QueueMessageResponse?> ReceiveOneAsync(string? queueName, CancellationToken ct)
    {
        var queue = GetQueue(queueName);
        var messages = await queue.ReceiveMessagesAsync(1, TimeSpan.FromMinutes(1), ct);
        var msg = messages.Value.FirstOrDefault();
        if (msg == null) return null;
        await queue.DeleteMessageAsync(msg.MessageId, msg.PopReceipt, ct);
        return new QueueMessageResponse(msg.MessageId, msg.Body.ToString(), msg.InsertedOn, msg.ExpiresOn, Convert.ToInt16(msg.DequeueCount));
    }
}
