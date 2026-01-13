using Microsoft.EntityFrameworkCore;
using Microservice1.Models;

namespace Microservice1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProcessedProduct> ProcessedProducts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("products");
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("name");
                
                entity.Property(e => e.Price)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasColumnName("price");
                
                entity.Property(e => e.Quantity)
                    .IsRequired()
                    .HasColumnName("quantity");
                
                entity.Property(e => e.Category)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("category");
                
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnName("created_at");
            });
            
            modelBuilder.Entity<ProcessedProduct>(entity =>
            {
                entity.ToTable("processed_products");
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.OriginalName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("original_name");
                
                entity.Property(e => e.ProcessedName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("processed_name");
                
                entity.Property(e => e.OriginalPrice)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasColumnName("original_price");
                
                entity.Property(e => e.ProcessedPrice)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasColumnName("processed_price");
                
                entity.Property(e => e.OriginalQuantity)
                    .IsRequired()
                    .HasColumnName("original_quantity");
                
                entity.Property(e => e.ProcessedQuantity)
                    .IsRequired()
                    .HasColumnName("processed_quantity");
                
                entity.Property(e => e.Category)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("category");
                
                entity.Property(e => e.ProcessedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnName("processed_at");
            });
        }
    }
}