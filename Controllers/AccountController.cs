using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace INVAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        [HttpPost("Login")]
        public IActionResult Login()
        {
               
        }




    }
}
