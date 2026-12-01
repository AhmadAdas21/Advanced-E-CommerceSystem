using High_Traffic_E_Commerce_Inventory_Order_System.DataBase;
using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.UserDtos;
using High_Traffic_E_Commerce_Inventory_Order_System.interfaces;
using High_Traffic_E_Commerce_Inventory_Order_System.models.UsersModels;
using Microsoft.EntityFrameworkCore;

namespace High_Traffic_E_Commerce_Inventory_Order_System.Services
{
    public class AuthinticationServices:IAuthinticationServices
    {
        private readonly DataBaseContext database;
        public AuthinticationServices(DataBaseContext database)
        {
            this.database = database;
        }
        public async Task<GetUser> SignInService(SignInDto user, CancellationToken cancellationToken)
        {
            if (user == null)
            {
                throw new ArgumentNullException("user");

            }
            var emailMatched = await database.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == user.Email);
            if (emailMatched == null)
            {
                throw new ArgumentException($"no user with this email {user.Email}", user.Email);

            }
            var passExist = await database.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Password == user.Password);
            if (passExist == null)
            {
                throw new ArgumentException("the passowrd is not correct");
            }
            return new GetUser
            {
                Email = user.Email,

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
                throw new ArgumentException(" this email is already registerd ");
            }
            var newUser = new User
            {
                Email = user.Email,
                Password = user.Password,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber
            };
            await database.Users.AddAsync(newUser);
            await database.SaveChangesAsync();
            return new GetUser
            {
                Email = user.Email,

            };
        }

    }
}
