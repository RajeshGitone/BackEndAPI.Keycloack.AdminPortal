using Microsoft.AspNetCore.Mvc;
using Keycloak.ASPNet.Angular.Api.Errors;

namespace Keycloak.ASPNet.Angular.Api.Controllers
{
    [Route("errors/{code}")]
    [ApiExplorerSettings(IgnoreApi =true)]
    public class ErrorController : BaseController
    {
        public IActionResult Error(int code)
        {
            return new ObjectResult(new ApiResponse(code));
        }
    }
}