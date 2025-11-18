using Nest;
using Microsoft.Extensions.Logging;

namespace Ledger.Infrastructure.Search;

public class ElasticsearchTransactionSearchService : ITransactionSearchService
{
    private readonly IElasticClient _elasticClient;
    private readonly ILogger<ElasticsearchTransactionSearchService> _logger;
    private const string IndexName = "transaction-history";

    public ElasticsearchTransactionSearchService(
        IElasticClient elasticClient,
        ILogger<ElasticsearchTransactionSearchService> logger)
    {
        _elasticClient = elasticClient;
        _logger = logger;
    }

    public async Task IndexTransactionAsync(TransactionDocument transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _elasticClient.IndexDocumentAsync(transaction);

            if (!response.IsValid)
            {
                _logger.LogError(
                    "Failed to index transaction {TransactionId}: {Error}",
                    transaction.Id,
                    response.OriginalException?.Message
                );
            }
            else
            {
                _logger.LogInformation("Indexed transaction {TransactionId}", transaction.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing transaction {TransactionId}", transaction.Id);
        }
    }

    public async Task<IEnumerable<TransactionDocument>> SearchTransactionsAsync(
        string query,
        int limit = 100,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var searchResponse = await _elasticClient.SearchAsync<TransactionDocument>(s => s
                .Index(IndexName)
                .Query(q => q
                    .MultiMatch(m => m
                        .Query(query)
                        .Fields(f => f
                            .Field(t => t.Description)
                            .Field(t => t.ReferenceId)
                            .Field(t => t.Type)
                        )
                    )
                )
                .Size(limit)
                .Sort(sort => sort.Descending(t => t.CreatedAt))
            );

            if (!searchResponse.IsValid)
            {
                _logger.LogError("Search query failed: {Error}", searchResponse.OriginalException?.Message);
                return Enumerable.Empty<TransactionDocument>();
            }

            return searchResponse.Documents;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching transactions");
            return Enumerable.Empty<TransactionDocument>();
        }
    }
}
