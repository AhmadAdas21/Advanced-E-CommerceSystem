using High_Traffic_E_Commerce_Inventory_Order_System.DataBase;
using High_Traffic_E_Commerce_Inventory_Order_System.models.customer_model;
using High_Traffic_E_Commerce_Inventory_Order_System.models.ProductsModel;
using High_Traffic_E_Commerce_Inventory_Order_System.models.OrderModel;
using Microsoft.EntityFrameworkCore;

namespace AdvancedE_CommerceTests.PerformanceTests
{
    public static class PerformanceSeeder
    {
        public static async Task SeedAsync(DataBaseContext database)
        {
            const int productCount = 50000;
            const int orderCount = 100000;
            const int batchSize = 1000;
          
            if (database.Database.GetDbConnection().Database!= "AdvancedCommercePerformanceDb")
            {
                throw new InvalidOperationException("A dedicated performance database is required.");
            }

            if (await database.Products.AnyAsync() ||await database.Orders.AnyAsync())
            {
                throw new InvalidOperationException("The performance database must be empty.");
            }

            var customer = new Customer
            {
                CustomerName = "Performance Customer",
                CustomerEmail = "performance@test.com",
                CustomerPhone = "0591234567",
                IsVip = false
            };

            database.Customers.Add(customer);
            await database.SaveChangesAsync();

            var customerId = customer.CustomerId;

           
            for (int i = 0; i < productCount; i += batchSize)
            {
                var products = new List<Product>();

                for (int j = i; j < i + batchSize; j++)
                {
                    products.Add(new Product
                    {
                        SKU = $"PERF-{j:D8}",
                        ProductName = $"Product {j}",
                        ProductDescription = "Performance Product",
                        ProductPrice = 100m,
                        AvailableStock = 1000,
                        IsActive = true
                    });
                }

                await database.Products.AddRangeAsync(products);
                await database.SaveChangesAsync();

                database.ChangeTracker.Clear();
            }

            var productIds = await database.Products.AsNoTracking().OrderBy(p => p.ProductId).Select(p => p.ProductId).ToListAsync();

           
            for (int i = 0; i < orderCount; i += batchSize)
            {
                var orders = new List<Order>();

                for (int j = i; j < i + batchSize; j++)
                {
                    var order = new Order
                    {
                        CustomerId = customerId,
                        RequestId = Guid.NewGuid(),
                        TotalAmount = 300m,
                        status = 1,
                        Items = new List<OrderItem>()
                    };

                    for (int k = 0; k < 3; k++)
                    {
                        order.Items.Add(new OrderItem
                        {
                            ProductId = productIds[
                                (j * 3 + k) % productIds.Count],

                            OrderQuantity = 1,
                            UnitPrice = 100m,
                            TotalPrice = 100m
                        });
                    }

                    orders.Add(order);
                }

                await database.Orders.AddRangeAsync(orders);
                await database.SaveChangesAsync();

                database.ChangeTracker.Clear();
            }
        }
    }
}