namespace StorageCrud.Models;

public record QueueSendRequest(
    string? QueueName,
    string MessageText
);

public record QueueMessageResponse(
    string MessageId,
    string MessageText,
    DateTimeOffset? InsertionTime,
    DateTimeOffset? ExpirationTime,
    int DequeueCount
);
