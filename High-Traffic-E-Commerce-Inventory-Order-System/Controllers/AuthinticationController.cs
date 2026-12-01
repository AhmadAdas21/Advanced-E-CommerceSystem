using High_Traffic_E_Commerce_Inventory_Order_System.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace High_Traffic_E_Commerce_Inventory_Order_System.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthinticationController:ControllerBase
    {
        private readonly IAuthinticationServices authinticationServices;
        public AuthinticationController(IAuthinticationServices authinticationServices)
        {
            this.authinticationServices = authinticationServices;
        }
    }
}
