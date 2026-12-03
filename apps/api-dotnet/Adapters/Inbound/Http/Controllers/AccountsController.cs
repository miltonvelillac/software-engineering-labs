using Microsoft.AspNetCore.Mvc;
using ApiDotnet.Core.Application.Account;
namespace ApiDotnet.Adapters.Inbound.Http.Controllers;

[ApiController]
[Route("accounts")]
public sealed class AccountsController(IAccount accountProvider) : ControllerBase
{
    [HttpPost("create")]
    public ActionResult<AccountModel> Create([FromBody] AccountCreateRequestModel request)
    {
        var account = accountProvider.Create(request);
        return CreatedAtAction(nameof(Create), new { id = account.Id }, account);
    }
}
