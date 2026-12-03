using High_Traffic_E_Commerce_Inventory_Order_System.models.UsersModels;

namespace High_Traffic_E_Commerce_Inventory_Order_System.interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user);

        string GenerateRefreshToken();

        string HashRefreshToken(string refreshToken);
    }
}
