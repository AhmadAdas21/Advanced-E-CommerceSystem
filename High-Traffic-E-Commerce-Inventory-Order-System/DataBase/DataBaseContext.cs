using High_Traffic_E_Commerce_Inventory_Order_System.Auditing;
using High_Traffic_E_Commerce_Inventory_Order_System.models.customer_model;
using High_Traffic_E_Commerce_Inventory_Order_System.models.JwtAuth;
using High_Traffic_E_Commerce_Inventory_Order_System.models.OrderModel;
using High_Traffic_E_Commerce_Inventory_Order_System.models.ProductsModel;
using High_Traffic_E_Commerce_Inventory_Order_System.models.UsersModels;
using Microsoft.EntityFrameworkCore;
namespace High_Traffic_E_Commerce_Inventory_Order_System.DataBase
{
    public class DataBaseContext : DbContext
    {
        public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; } 
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            

            modelBuilder.Entity<Product>().HasIndex(product => product.SKU).IsUnique();

            modelBuilder.Entity<Order>().Property(Order=>Order.TotalAmount).HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(18, 2);
            modelBuilder.Entity<OrderItem>().Property(oi => oi.TotalPrice).HasPrecision(18, 2);

            modelBuilder.Entity<Product>().Property(product=>product.ProductPrice).HasPrecision(18, 2);
            modelBuilder.Entity<Product>().Property(product => product.RowVersion).IsRowVersion();
            modelBuilder.Entity<Order>().HasOne(order => order.Customer).WithMany(Customer => Customer.Orders).HasForeignKey(order => order.CustomerId).OnDelete(DeleteBehavior.NoAction);
            
            modelBuilder.Entity<OrderItem>().HasOne(orderItem=>orderItem.Product).WithMany().HasForeignKey(orderItem=>orderItem.ProductId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Order>().HasIndex(o => o.RequestId).IsUnique();
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.Property(a => a.Operation).HasMaxLength(100).IsRequired();

                entity.Property(a => a.Outcome).HasMaxLength(20).IsRequired();
            });
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<User>().Property(u => u.Email).IsRequired();

            modelBuilder.Entity<User>().Property(u => u.PasswordHash).IsRequired();
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(t => t.Id);

                entity.HasIndex(t => t.TokenHash).IsUnique();

                entity.HasIndex(t => t.FamilyId);

                entity.HasIndex(t => t.UserId);

                entity.Property(t => t.TokenHash).HasMaxLength(64).IsRequired();

                entity.Property(t => t.RowVersion).IsRowVersion();

                entity.HasOne(t => t.User).WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);

                entity.Ignore(t => t.IsActive);

                entity.Ignore(t => t.IsExpired);

                entity.Ignore(t => t.IsRevoked);
            });
            modelBuilder.Entity<Customer>().HasOne(c => c.User).WithOne(u => u.Customer).HasForeignKey<Customer>(c => c.UserId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>().HasIndex(c => c.UserId).IsUnique().HasFilter("[UserId] IS NOT NULL");
        }

    }
}
