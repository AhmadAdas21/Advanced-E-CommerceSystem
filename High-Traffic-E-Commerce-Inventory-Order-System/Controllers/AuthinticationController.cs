using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.UserDtos;
using High_Traffic_E_Commerce_Inventory_Order_System.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace High_Traffic_E_Commerce_Inventory_Order_System.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthinticationController : ControllerBase
    {
        private readonly IAuthinticationServices authinticationServices;
        public AuthinticationController(IAuthinticationServices authinticationServices)
        {
            this.authinticationServices = authinticationServices;
        }

        [HttpPost("signin")]
        [AllowAnonymous]
        public async Task<IActionResult> SignInService(SignInDto user, CancellationToken cancellationToken)
        {
            var existUser = await authinticationServices.SignInService(user, cancellationToken);
            return Ok(existUser);
        }

        [HttpPost("signup")]
        [AllowAnonymous]
        public async Task<IActionResult> SignUpService(SignUpDto user, CancellationToken cancellationToken)
        {
            var newUser = await authinticationServices.SignUpService(user, cancellationToken);
           
            return Created(string.Empty, newUser);
        }
    }
}
