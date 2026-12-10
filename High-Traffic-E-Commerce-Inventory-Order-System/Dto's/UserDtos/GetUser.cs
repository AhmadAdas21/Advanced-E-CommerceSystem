namespace High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.UserDtos
{
    public record GetUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

    }
}
