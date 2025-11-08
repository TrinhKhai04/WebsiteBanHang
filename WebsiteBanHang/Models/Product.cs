using System.ComponentModel.DataAnnotations;

namespace WebsiteBanHang.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Range(0.01, 100000000)]
        public decimal Price { get; set; }

        public string Description { get; set; }
        public string? ImageUrl { get; set; }

        // Quan hệ
        public List<ProductImage>? Images { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }
        public List<ProductVariant>? Variants { get; set; }

        // 🆕 ===== THÊM TRƯỜNG TỒN KHO =====
        [Range(0, int.MaxValue)]
        public int Stock { get; set; } = 0;
    }
}
