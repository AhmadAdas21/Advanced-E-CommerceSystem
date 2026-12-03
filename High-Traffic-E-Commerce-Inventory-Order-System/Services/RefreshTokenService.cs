using High_Traffic_E_Commerce_Inventory_Order_System.DataBase;
using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.AuthDtos;
using High_Traffic_E_Commerce_Inventory_Order_System.interfaces;
using High_Traffic_E_Commerce_Inventory_Order_System.models.JwtAuth;
using Microsoft.EntityFrameworkCore;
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
        private async Task LockFamilyAsync(Guid familyId,CancellationToken cancellationToken)
        {
            var resource = $"RefreshTokenFamily:{familyId}";

            await database.Database.ExecuteSqlInterpolatedAsync(
                $@"
        DECLARE @result int;

        EXEC @result = sp_getapplock
            @Resource = {resource},
            @LockMode = 'Exclusive',
            @LockOwner = 'Transaction',
            @LockTimeout = 5000;

        IF @result < 0
            THROW 50001, 'Unable to lock token family', 1;
        ",cancellationToken);
        }

        private async Task RevokeFamilyAsync(Guid familyId,CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            await database.RefreshTokens.Where(t =>t.FamilyId == familyId &&t.RevokedAtUtc == null).ExecuteUpdateAsync(setters => setters.SetProperty(t => t.RevokedAtUtc,(DateTime?)now),cancellationToken);
        }
        public async Task<AuthResponse> RotateAsync(string refreshToken,CancellationToken cancellationToken)
        {
            var tokenHash =jwtService.HashRefreshToken(refreshToken);
            var tokenReference = await database.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(t => t.TokenHash == tokenHash,cancellationToken);
            if (tokenReference == null)
            {
                throw new UnauthorizedAccessException("Invalid refresh token");
            }



            await using var transaction =await database.Database.BeginTransactionAsync(cancellationToken);
            await LockFamilyAsync(tokenReference.FamilyId,cancellationToken);
            var existingToken = await database.RefreshTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);
            if (existingToken == null)
            {
                throw new UnauthorizedAccessException("Invalid refresh token");
            }
            if (existingToken.IsRevoked)
            {
                await RevokeFamilyAsync(existingToken.FamilyId,cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                throw new UnauthorizedAccessException("Invalid refresh token");
            }
            


            if (existingToken.IsExpired)
            {
                throw new UnauthorizedAccessException("Invalid refresh token");
            }

            var now = DateTime.UtcNow;
            var newRawToken =jwtService.GenerateRefreshToken();
            var newRefreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = existingToken.UserId,

                FamilyId = existingToken.FamilyId,

                TokenHash = jwtService.HashRefreshToken(newRawToken),

                CreatedAtUtc = now,

                ExpiresAtUtc = existingToken.ExpiresAtUtc
            };
            
           
            existingToken.RevokedAtUtc = now;

            existingToken.ReplacedByTokenId =newRefreshToken.Id;

            var accessToken =jwtService.GenerateAccessToken(existingToken.User);

            await database.RefreshTokens.AddAsync(newRefreshToken,cancellationToken);

            await database.SaveChangesAsync( cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new AuthResponse
            {
                UserId = existingToken.UserId,

                Email = existingToken.User.Email!,

                Role = existingToken.User.Role,

                AccessToken = accessToken,

                RefreshToken = newRawToken
            };
        }
        public async Task RevokeAsync(string refreshToken,CancellationToken cancellationToken)
        {
            var tokenHash =jwtService.HashRefreshToken(refreshToken);

            var existingToken = await database.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(t => t.TokenHash == tokenHash,cancellationToken);

            if (existingToken == null)
            {
                return;
            }
            await using var transaction =await database.Database.BeginTransactionAsync(cancellationToken);
            await LockFamilyAsync(existingToken.FamilyId,cancellationToken);
            await RevokeFamilyAsync(existingToken.FamilyId,cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }



    }
}
