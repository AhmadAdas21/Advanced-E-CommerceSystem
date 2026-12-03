using High_Traffic_E_Commerce_Inventory_Order_System.models.UsersModels;

namespace High_Traffic_E_Commerce_Inventory_Order_System.models.JwtAuth
{
    public class RefreshToken
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public string TokenHash { get; set; } = string.Empty;

        public Guid FamilyId { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime ExpiresAtUtc { get; set; }

        public DateTime? RevokedAtUtc { get; set; }

        public Guid? ReplacedByTokenId { get; set; }

        public byte[] RowVersion { get; set; } = null!;

        public bool IsExpired =>DateTime.UtcNow >= ExpiresAtUtc;

        public bool IsRevoked =>RevokedAtUtc.HasValue;

        public bool IsActive =>!IsExpired && !IsRevoked;
    }
}
