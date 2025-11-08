using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteBanHang.Models
{
    /// <summary>
    /// Đại diện cho đơn vị vận chuyển (Carrier) — có thể là nội bộ hoặc đối tác.
    /// </summary>
    public class Carrier
    {
        [Key]
        public int Id { get; set; }

        // 🔹 Mã định danh ngắn gọn (GHN, GHTK, INHOUSE, v.v.)
        [Required(ErrorMessage = "Vui lòng nhập mã hãng vận chuyển")]
        [MaxLength(50, ErrorMessage = "Mã hãng tối đa 50 ký tự")]
        public string Code { get; set; } = "INHOUSE";

        // 🔹 Tên hiển thị đầy đủ của hãng
        [Required(ErrorMessage = "Vui lòng nhập tên hãng vận chuyển")]
        [MaxLength(100, ErrorMessage = "Tên hãng tối đa 100 ký tự")]
        public string Name { get; set; } = "Giao nội bộ";

        // 🔹 Trạng thái kích hoạt (Active/Inactive)
        public bool IsActive { get; set; } = true;

        // 🔹 Nếu là đối tác có API (GHN, GHTK...), lưu BaseUrl
        [MaxLength(200)]
        [Display(Name = "API Base URL")]
        public string? ApiBaseUrl { get; set; }

        // 🔹 Khóa truy cập API (nếu có)
        [MaxLength(200)]
        [Display(Name = "API Key")]
        public string? ApiKey { get; set; }

        // 🔹 Ngày tạo / cập nhật (tự động khi cần)
        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? UpdatedAt { get; set; }
    }
}
