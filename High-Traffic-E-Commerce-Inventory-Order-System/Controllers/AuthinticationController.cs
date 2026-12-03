using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.AuthDtos;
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
        private readonly IRefreshTokenService refreshTokenService;

        public AuthinticationController(IAuthinticationServices authinticationServices, IRefreshTokenService refreshTokenService)
        {
            this.authinticationServices = authinticationServices;
            this.refreshTokenService = refreshTokenService;
        }

        [HttpPost("signin")]
        [AllowAnonymous]
        public async Task<IActionResult> SignInService(SignInDto user,CancellationToken cancellationToken)
        {
            try
            {
                var existUser = await authinticationServices.SignInService(user, cancellationToken);

                return Ok(existUser);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Message = "Invalid email or password"
                });
            }
        }

        [HttpPost("signup")]
        [AllowAnonymous]
        public async Task<IActionResult> SignUpService(SignUpDto user,CancellationToken cancellationToken)
        {
            try
            {
                var newUser = await authinticationServices.SignUpService(user, cancellationToken);

                return Created(string.Empty, newUser);
            }
            catch (InvalidOperationException ex)
                when (ex.Message == "Email already registered")
            {
                return Conflict(new
                {
                    Message = "Account registration conflict"
                });
            }
        }
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh(RefreshTokenRequest request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await refreshTokenService.RotateAsync(request.RefreshToken,cancellationToken);

                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Message = "Invalid refresh token"
                });
            }
        }
        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout(RefreshTokenRequest request,CancellationToken cancellationToken)
        {
            await refreshTokenService.RevokeAsync( request.RefreshToken,cancellationToken);
            return NoContent();
        }
    }
}
