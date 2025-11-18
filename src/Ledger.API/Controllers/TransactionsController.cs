using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ledger.Application.Commands.Transactions;
using Ledger.Application.Queries.Transactions;

namespace Ledger.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(IMediator mediator, ILogger<TransactionsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("transfer")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request, CancellationToken cancellationToken)
    {
        var command = new TransferCommand(
            request.SourceAccountId,
            request.DestinationAccountId,
            request.Amount,
            request.Currency,
            request.Description,
            request.ReferenceId
        );

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetTransaction), new { id = result.Data!.TransactionId }, result.Data);
    }

    [HttpPost("deposit")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Deposit([FromBody] DepositRequest request, CancellationToken cancellationToken)
    {
        var command = new DepositCommand(
            request.DestinationAccountId,
            request.Amount,
            request.Currency,
            request.Description,
            request.ReferenceId
        );

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetTransaction), new { id = result.Data!.TransactionId }, result.Data);
    }

    [HttpPost("withdrawal")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Withdraw([FromBody] WithdrawalRequest request, CancellationToken cancellationToken)
    {
        var command = new WithdrawCommand(
            request.SourceAccountId,
            request.Amount,
            request.Currency,
            request.Description,
            request.ReferenceId
        );

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(GetTransaction), new { id = result.Data!.TransactionId }, result.Data);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TransactionDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTransaction(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetTransactionByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return Ok(result.Data);
    }

    [HttpGet]
    [ProducesResponseType(typeof(TransactionHistoryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTransactionHistory(
        [FromQuery] Guid accountId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTransactionHistoryQuery(accountId, pageNumber, pageSize);
        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Data);
    }
}

public record TransferRequest(
    Guid SourceAccountId,
    Guid DestinationAccountId,
    decimal Amount,
    string Currency,
    string? Description = null,
    string? ReferenceId = null
);

public record DepositRequest(
    Guid DestinationAccountId,
    decimal Amount,
    string Currency,
    string? Description = null,
    string? ReferenceId = null
);

public record WithdrawalRequest(
    Guid SourceAccountId,
    decimal Amount,
    string Currency,
    string? Description = null,
    string? ReferenceId = null
);
