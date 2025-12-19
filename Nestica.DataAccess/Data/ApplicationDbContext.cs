using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Nestica.Models;

namespace Nestica.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // باقي الـ DbSets
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<HanyProduct> hanyProducts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Setting> Settings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ⬅️ ده أهم حاجة: base.OnModelCreating علشان Identity
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
         new Category
         {
             Id = 1,
             Name = "إلكترونيات",
             Description = "منتجات إلكترونية",
             ImageUrl = "/images/categories/3.jpg", // ⬅️ أضفنا ImageUrl
             IsActive = true,
             CreatedAt = new DateTime(2024, 1, 1)
         },
         new Category
         {
             Id = 2,
             Name = "ملابس",
             Description = "ملابس رجالية ونسائية",
             ImageUrl = "/images/categories/1.jpg", // ⬅️ أضفنا ImageUrl
             IsActive = true,
             CreatedAt = new DateTime(2024, 1, 1)
         },
         new Category
         {
             Id = 3,
             Name = "أثاث",
             Description = "أثاث منزلي ومكتبي",
             ImageUrl = "/images/categories/2.jpg", // ⬅️ أضفنا ImageUrl
             IsActive = true,
             CreatedAt = new DateTime(2024, 1, 1)
         }
     );

            // بيانات المنتجات
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "طقم 14",
                    Description = "ركنه خشب",
                    Price = 25000,
                   // StockQuantity = 10,
                    CategoryId = 1,
                    ImageUrl = "/images/products/4.jpg",
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1),
                    UpdatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    Id = 2,
                    Name = "طقم S23",
                    Description = "دوبار",
                    Price = 18000,
                    //StockQuantity = 15,
                    CategoryId = 1,
                    ImageUrl = "/images/products/3.jpg",
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1),
                    UpdatedAt = new DateTime(2024, 1, 1)
                },
                new Product
                {
                    Id = 3,
                    Name = "ركنه",
                    Description = "طقم حديد",
                    Price = 150,
                   // StockQuantity = 50,
                    CategoryId = 2,
                    ImageUrl = "/images/products/2.jpg",
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1),
                    UpdatedAt = new DateTime(2024, 1, 1)
                }
            );

            // بيانات الأدمن
            modelBuilder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id = "1",
                    UserName = "admin",
                    Email = "admin@store.com",
                   // FullName = "Administrator",
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                    // PasswordHash سيتم تعيينه من خلال Identity
                }
            );
        }
    }
}