using System.Text.Json.Serialization;
using High_Traffic_E_Commerce_Inventory_Order_System.models.customer_model;

namespace High_Traffic_E_Commerce_Inventory_Order_System.models.UsersModels
{
    public class User
    {
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; } 
        public string? PhoneNumber { get; set; }
        
        public string Role { get; set; } = UserRoles.User;
        
        [JsonIgnore]
        public string PasswordHash { get; set; } = string.Empty;

        [JsonIgnore]
        public Customer? Customer { get; set; }
    }
}
