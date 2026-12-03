using Microsoft.AspNetCore.Mvc;
using ApiDotnet.Core.Application.Account;
using ApiDotnet.Core.Application.Account.Create;
using ApiDotnet.Core.Application.Account.Get;
using ApiDotnet.Core.Application.Account.Update;

namespace ApiDotnet.Adapters.Inbound.Http.Controllers;

[ApiController]
[Route("accounts")]
public sealed class AccountsController(IAccountCreate accountCreate, IAccountGet accountGet, IAccountUpdate accountUpdate) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AccountModel>> Create(
        [FromBody] AccountCreateRequestModel request,
        CancellationToken cancellationToken)
    {
        try
        {
            var account = await accountCreate.ExecuteAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, account);
        }
        catch (AccountValidationException exception)
        {
            return ValidationProblem(new ValidationProblemDetails(exception.Errors));
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AccountModel>> Get(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await accountGet.ExecuteAsync(id, cancellationToken));
        }
        catch (AccountNotFoundException exception)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: exception.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AccountModel>> Update(Guid id, [FromBody] AccountUpdateRequestModel request, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await accountUpdate.ExecuteAsync(id, request, cancellationToken));
        }
        catch (AccountValidationException exception)
        {
            return ValidationProblem(new ValidationProblemDetails(exception.Errors));
        }
        catch (AccountNotFoundException exception)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: exception.Message);
        }
        catch (AccountConcurrencyException exception)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Account version conflict", detail: exception.Message);
        }
    }
}
