using ApiDotnet.Core.Application.Help;
using Microsoft.AspNetCore.Mvc;

namespace ApiDotnet.Adapters.Inbound.Http.Controllers;

[ApiController]
[Route("help")]
public sealed class HelpController(IGetHelp getHelp) : ControllerBase
{
    [HttpGet]
    public ActionResult<HelpInfo> Get() => Ok(getHelp.Execute());
}
