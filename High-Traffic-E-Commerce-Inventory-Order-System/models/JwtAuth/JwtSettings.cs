namespace High_Traffic_E_Commerce_Inventory_Order_System.models.JwtAuth
{
    public class JwtSettings
    {
        public string SecretKey { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public int AccessTokenExpirationMinutes { get; set; } = 20;

        public int RefreshTokenExpirationDays { get; set; } = 1;
    }
}