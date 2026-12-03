using Microsoft.AspNetCore.Mvc;
using ApiDotnet.Core.Application.Account;
using ApiDotnet.Core.Application.Account.Create;

namespace ApiDotnet.Adapters.Inbound.Http.Controllers;

[ApiController]
[Route("accounts")]
public sealed class AccountsController(IAccountCreate accountCreate) : ControllerBase
{
    [HttpPost]
    public ActionResult<AccountModel> Create([FromBody] AccountCreateRequestModel request)
    {
        try
        {
            var account = accountCreate.Execute(request);
            return StatusCode(StatusCodes.Status201Created, account);
        }
        catch (AccountValidationException exception)
        {
            return ValidationProblem(new ValidationProblemDetails(exception.Errors));
        }
    }
}
