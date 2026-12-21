using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.AuthDtos;
using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.UserDtos;

namespace High_Traffic_E_Commerce_Inventory_Order_System.interfaces
{
    public interface IAuthinticationServices
    {
        public Task<AuthResponse> SignInService(SignInDto user, CancellationToken cancellationToken);
        public Task<GetUser>SignUpService(SignUpDto user, CancellationToken cancellationToken);
    }
}
