using Microsoft.AspNetCore.Mvc;
using ApiDotnet.Core.Application.Account;
using ApiDotnet.Core.Application.Account.Create;

namespace ApiDotnet.Adapters.Inbound.Http.Controllers;

[ApiController]
[Route("accounts")]
public sealed class AccountsController(IAccountCreate accountCreate) : ControllerBase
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
}
