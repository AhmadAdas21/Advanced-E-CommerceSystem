using Azure.Core;
using High_Traffic_E_Commerce_Inventory_Order_System.DataBase;
using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.AuthDtos;
using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.UserDtos;
using High_Traffic_E_Commerce_Inventory_Order_System.interfaces;
using High_Traffic_E_Commerce_Inventory_Order_System.models.customer_model;
using High_Traffic_E_Commerce_Inventory_Order_System.models.UsersModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace High_Traffic_E_Commerce_Inventory_Order_System.Services
{
    public class AuthinticationServices:IAuthinticationServices
    {
        private readonly DataBaseContext database;
        private readonly IPasswordHasher<User> passwordHasher;
        private readonly IJwtService jwtService;
        private readonly IRefreshTokenService refreshTokenService;
        public AuthinticationServices(DataBaseContext database,IPasswordHasher<User>passwordHasher,IJwtService jwtService,IRefreshTokenService refreshTokenService)
        {
            this.database = database;
            this.passwordHasher = passwordHasher;
            this.jwtService = jwtService;
            this.refreshTokenService = refreshTokenService;
        }
        public async Task<AuthResponse> SignInService(SignInDto user, CancellationToken cancellationToken)
        {
            if (user == null)
            {
                throw new ArgumentNullException("user");
            }

            var existingUser = await database.Users.FirstOrDefaultAsync(x => x.Email == user.Email, cancellationToken);
            if (existingUser == null)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            var verificationPass = passwordHasher.VerifyHashedPassword(existingUser, existingUser.PasswordHash, user.Password!);


            if (verificationPass == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            if (verificationPass == PasswordVerificationResult.SuccessRehashNeeded)
            {
                existingUser.PasswordHash = passwordHasher.HashPassword(existingUser, user.Password!);
                await database.SaveChangesAsync(cancellationToken);
                
            }

            var accessToken =jwtService.GenerateAccessToken(existingUser);

            var refreshToken =await refreshTokenService.CreateAsync(existingUser.UserId,cancellationToken);

            return new AuthResponse
            {
                UserId = existingUser.UserId,
                Email = existingUser.Email!,
                Role = existingUser.Role,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }
        public async Task<GetUser> SignUpService(SignUpDto user, CancellationToken cancellationToken)
        {
            if (user == null)
            {
                throw new ArgumentNullException("user");

            }
            var emailExistAlready = await database.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == user.Email);
            if (emailExistAlready != null)
            {
                throw new InvalidOperationException("Email already registered");
            }
            var newUser = new User
            {
                Email = user.Email,
              //  PasswordHash = user.Password,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber
            };
            newUser.PasswordHash = passwordHasher.HashPassword(newUser,user.Password!);
            var customer = new Customer
            {
                User = newUser,

                CustomerName =$"{newUser.FirstName} {newUser.LastName}".Trim(),
                CustomerEmail = newUser.Email!,
                CustomerPhone = newUser.PhoneNumber ?? string.Empty,
                IsVip = false
            };

            await database.Customers.AddAsync(customer,cancellationToken);
            try
            {
                await database.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx&& (sqlEx.Number == 2601|| sqlEx.Number == 2627))
            {
                throw new InvalidOperationException("Email already registered",ex);
            }
            return new GetUser
            {
                Email = user.Email,

            };
        }

    }
}
