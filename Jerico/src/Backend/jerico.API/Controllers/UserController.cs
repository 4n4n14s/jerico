using Microsoft.AspNetCore.Mvc;
using Jerico.Communication.Request;
using Jerico.Communication.Response;

namespace Jerico.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType( typeof(ResponseRegisterUserJson), StatusCodes.Status201Created)]
        public IActionResult Register(RequesteRegisterUserJson request)
        {
            return Created();
        }
    }
}
