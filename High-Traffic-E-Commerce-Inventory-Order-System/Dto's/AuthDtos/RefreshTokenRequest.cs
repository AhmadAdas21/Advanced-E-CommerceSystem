using System.ComponentModel.DataAnnotations;

namespace High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.AuthDtos
{
    public record RefreshTokenRequest
    {
        [Required]
        [MaxLength(256)]
        public string RefreshToken { get; init; } = string.Empty;
    }
}
