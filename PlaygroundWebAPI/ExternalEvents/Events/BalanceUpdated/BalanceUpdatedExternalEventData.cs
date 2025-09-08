namespace PlaygroundWebAPI.ExternalEvents.Events.BalanceUpdated;

public readonly struct BalanceUpdatedExternalEventData
{
    public required BalanceUpdatedResource Resource { get; init; }
    public required int Amount { get; init; }
    public required int BalanceId { get; init; }
    public required string ChannelName { get; init; }
    public required string Currency { get; init; }
    public required string OccurredAt { get; init; }
    public required double PostTransactionBalanceAmount { get; init; }
    public required int StepId { get; init; }
    public required string TransactionType { get; init; }
    public required string TransferReference { get; init; }
}

public readonly struct BalanceUpdatedResource
{
    public required int Id { get; init; }
    public required int ProfileId { get; init; }
    public required string Type { get; init; }
}