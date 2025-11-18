namespace Ledger.Infrastructure.Search;

public interface ITransactionSearchService
{
    Task IndexTransactionAsync(TransactionDocument transaction, CancellationToken cancellationToken = default);
    Task<IEnumerable<TransactionDocument>> SearchTransactionsAsync(string query, int limit = 100, CancellationToken cancellationToken = default);
}

public class TransactionDocument
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public Guid? SourceAccountId { get; set; }
    public Guid? DestinationAccountId { get; set; }
    public string? Description { get; set; }
    public string? ReferenceId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
