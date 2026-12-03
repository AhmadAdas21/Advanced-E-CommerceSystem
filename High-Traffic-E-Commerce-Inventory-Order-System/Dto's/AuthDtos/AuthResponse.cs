namespace High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.AuthDtos
{
    public record AuthResponse
    {
        public int UserId { get; init; }

        public string Email { get; init; } = string.Empty;

        public string Role { get; init; } = string.Empty;

        public string AccessToken { get; init; } = string.Empty;

        public string TokenType { get; init; } = "Bearer";
        public string RefreshToken { get; init; } = string.Empty;
    }
}
