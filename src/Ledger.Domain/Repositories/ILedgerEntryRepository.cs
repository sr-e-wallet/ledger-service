using Ledger.Domain.Entities;

namespace Ledger.Domain.Repositories;

public interface ILedgerEntryRepository
{
    Task<LedgerEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<LedgerEntry>> GetByTransactionIdAsync(Guid transactionId, CancellationToken cancellationToken = default);
    Task<IEnumerable<LedgerEntry>> GetByAccountIdAsync(Guid accountId, int limit = 100, CancellationToken cancellationToken = default);
    Task<LedgerEntry> AddAsync(LedgerEntry entry, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<LedgerEntry> entries, CancellationToken cancellationToken = default);
}
