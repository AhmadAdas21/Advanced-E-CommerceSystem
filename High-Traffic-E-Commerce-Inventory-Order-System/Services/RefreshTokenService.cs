using High_Traffic_E_Commerce_Inventory_Order_System.DataBase;
using High_Traffic_E_Commerce_Inventory_Order_System.interfaces;
using High_Traffic_E_Commerce_Inventory_Order_System.models.JwtAuth;
using Microsoft.Extensions.Options;

namespace High_Traffic_E_Commerce_Inventory_Order_System.Services
{
    public class RefreshTokenService:IRefreshTokenService
    {
        private readonly DataBaseContext database;
        private readonly IJwtService jwtService;
        private readonly JwtSettings jwtSettings;
        public RefreshTokenService(DataBaseContext database, IJwtService jwtService,IOptions<JwtSettings> options)
        {
            this.database = database;
            this.jwtService = jwtService;
            this.jwtSettings = options.Value;
        }
        public async Task<string> CreateAsync(int userId,CancellationToken cancellationToken)
        {
            var rawToken = jwtService.GenerateRefreshToken();

            var now = DateTime.UtcNow;

            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),

                UserId = userId,

                TokenHash = jwtService.HashRefreshToken(rawToken),

                FamilyId = Guid.NewGuid(),

                CreatedAtUtc = now,

                ExpiresAtUtc = now.AddDays(jwtSettings.RefreshTokenExpirationDays)
            };

            await database.RefreshTokens.AddAsync(refreshToken,cancellationToken);

            await database.SaveChangesAsync(cancellationToken);
            
            return rawToken;
        }




    }
}
