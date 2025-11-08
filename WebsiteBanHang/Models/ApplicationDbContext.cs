using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebsiteBanHang.Models
{
    /// <summary>
    /// DbContext quản lý tất cả entity trong hệ thống
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // ====== Bảng hiện có ======
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Coupon> Coupons { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<ImportReceipt> ImportReceipts { get; set; }
        public DbSet<ImportReceiptDetail> ImportReceiptDetails { get; set; }

        // ====== Giao hàng ======
        public DbSet<Carrier> Carriers { get; set; }
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<ShipmentItem> ShipmentItems { get; set; }
        public DbSet<ShipmentEvent> ShipmentEvents { get; set; }

        // ================= Fluent API =================
        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // --- Carrier ---
            b.Entity<Carrier>(e =>
            {
                e.HasIndex(x => x.Code).IsUnique();
                e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            });

            // --- Shipment ---
            b.Entity<Shipment>(e =>
            {
                // Quan hệ
                e.HasOne(x => x.Order)
                 .WithMany(o => o.Shipments)
                 .HasForeignKey(x => x.OrderId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Carrier)
                 .WithMany()
                 .HasForeignKey(x => x.CarrierId)
                 .OnDelete(DeleteBehavior.SetNull);

                // Money/decimal
                e.Property(x => x.ShippingFee).HasPrecision(18, 2);
                e.Property(x => x.CodAmount).HasPrecision(18, 2);

                // Độ dài chuỗi hay dùng
                e.Property(x => x.FromPhone).HasMaxLength(30);
                e.Property(x => x.ToPhone).HasMaxLength(30);
                e.Property(x => x.Status).HasMaxLength(40);
                e.Property(x => x.TrackingCode).HasMaxLength(100);

                // Index
                e.HasIndex(x => new { x.OrderId, x.CreatedAt });
                e.HasIndex(x => x.Status);
                e.HasIndex(x => x.TrackingCode).IsUnique(false);

                // Default timestamps (server side)
                e.Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                e.Property(x => x.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // --- ShipmentItem ---
            // --- ShipmentItem ---
            b.Entity<ShipmentItem>(e =>
            {
                e.HasOne(x => x.Shipment)
                 .WithMany(s => s.Items)
                 .HasForeignKey(x => x.ShipmentId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.OrderDetail)
                 .WithMany()
                 .HasForeignKey(x => x.OrderDetailId)
                 .OnDelete(DeleteBehavior.Restrict);

                // Model hiện tại KHÔNG có UnitPrice/Total → không map gì thêm
                // Nếu bạn có property tính toán Total trong code, hãy bỏ qua map:
                // e.Ignore(x => x.Total);
            });


            // --- ShipmentEvent ---
            // --- ShipmentEvent ---
            b.Entity<ShipmentEvent>(e =>
            {
                e.HasOne(x => x.Shipment)
                 .WithMany(s => s.Events)
                 .HasForeignKey(x => x.ShipmentId)
                 .OnDelete(DeleteBehavior.Cascade);

                // Model của bạn dùng EventTime (không phải CreatedAt)
                e.HasIndex(x => new { x.ShipmentId, x.EventTime });
                e.Property(x => x.EventTime).HasDefaultValueSql("GETUTCDATE()");
            });


            // --- Order ---
            b.Entity<Order>(e =>
            {
                e.Property(x => x.TotalPrice).HasPrecision(18, 2);
                e.Property(x => x.DiscountAmount).HasPrecision(18, 2);
                e.Property(x => x.ShippingFee).HasPrecision(18, 2);
                e.Property(x => x.Status).HasMaxLength(40);
                e.Property(x => x.ShippingStatus).HasMaxLength(30);
            });

            // --- OrderDetail ---
            b.Entity<OrderDetail>(e =>
            {
                e.Property(x => x.Price).HasPrecision(18, 2);
                // e.Property(x => x.Total).HasPrecision(18, 2);
            });

            // --- Product ---
            b.Entity<Product>(e =>
            {
                e.Property(x => x.Price).HasPrecision(18, 2);
                e.HasOne(x => x.Category)
                 .WithMany()
                 .HasForeignKey(x => x.CategoryId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }

        // Tự cập nhật UpdatedAt cho Shipment mỗi khi sửa
        public override Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            var entries = ChangeTracker.Entries<Shipment>()
                .Where(e => e.State == EntityState.Modified);

            foreach (var e in entries)
                e.Entity.UpdatedAt = DateTime.UtcNow;

            return base.SaveChangesAsync(ct);
        }

        // (tuỳ chọn) nếu bạn dùng SaveChanges() sync ở vài nơi
        public override int SaveChanges()
        {
            var entries = ChangeTracker.Entries<Shipment>()
                .Where(e => e.State == EntityState.Modified);

            foreach (var e in entries)
                e.Entity.UpdatedAt = DateTime.UtcNow;

            return base.SaveChanges();
        }
    }
}
