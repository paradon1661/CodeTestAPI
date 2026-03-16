using Microsoft.EntityFrameworkCore;
using MyApi.Entities;

namespace MyApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    //public DbSet<Cart> Carts => Set<Cart>();
    //public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        // Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.Price).HasPrecision(18, 2).IsRequired();

            // Seed mock data
            entity.HasData(
                new Product { Id = 1, Name = "iPhone 15 Pro", Description = "สมาร์ทโฟนจาก Apple", Price = 42900m, StockQuantity = 50, CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Product { Id = 2, Name = "Samsung Galaxy S24", Description = "สมาร์ทโฟนจาก Samsung", Price = 35900m, StockQuantity = 40, CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Product { Id = 3, Name = "MacBook Air M3", Description = "โน้ตบุ๊กจาก Apple", Price = 42900m, StockQuantity = 20, CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Product { Id = 4, Name = "Sony WH-1000XM5", Description = "หูฟัง Noise Cancelling", Price = 12900m, StockQuantity = 100, CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Product { Id = 5, Name = "iPad Pro 12.9\"", Description = "แท็บเล็ตจาก Apple", Price = 38900m, StockQuantity = 30, CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        });

        //// Cart
        //modelBuilder.Entity<Cart>(entity =>
        //{
        //    entity.ToTable("Carts");
        //    entity.HasKey(x => x.Id);
        //    entity.HasMany(x => x.Items)
        //          .WithOne(x => x.Cart)
        //          .HasForeignKey(x => x.CartId)
        //          .OnDelete(DeleteBehavior.Cascade);
        //});

        //// CartItem
        //modelBuilder.Entity<CartItem>(entity =>
        //{
        //    entity.ToTable("CartItems");
        //    entity.HasKey(x => x.Id);
        //    entity.HasOne(x => x.Product)
        //          .WithMany()
        //          .HasForeignKey(x => x.ProductId)
        //          .OnDelete(DeleteBehavior.Restrict);
        //});
    }
}
