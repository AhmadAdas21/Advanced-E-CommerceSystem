using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.AuthDtos;

namespace High_Traffic_E_Commerce_Inventory_Order_System.interfaces
{
    public interface IRefreshTokenService
    {
        Task<string> CreateAsync(int userId,CancellationToken cancellationToken);

        Task<AuthResponse> RotateAsync(string refreshToken,CancellationToken cancellationToken);

        Task RevokeAsync(string refreshToken,CancellationToken cancellationToken);
    }
}
