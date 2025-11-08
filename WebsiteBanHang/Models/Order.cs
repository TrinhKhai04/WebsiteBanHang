using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebsiteBanHang.Models
{
    /// <summary>
    /// Đơn hàng bán lẻ. Lưu ý:
    /// - Tổng tiền/giảm giá/phí ship dùng decimal(18,2).
    /// - Trạng thái đơn (Status) độc lập với trạng thái giao hàng (ShippingStatus).
    /// - Để thuận tiện, vẫn giữ các trường cũ (CustomerName, PhoneNumber, ShippingAddress).
    ///   Đồng thời bổ sung các trường tách nhỏ địa chỉ “ShipTo*” để dùng cho vận chuyển.
    /// </summary>
    public class Order
    {
        // ====== Khóa & liên kết người dùng ======
        public int Id { get; set; }

        /// <summary>Khóa người dùng (AspNetUsers.Id)</summary>
        [Required]
        public string UserId { get; set; } = default!;

        [ForeignKey(nameof(UserId))]
        [ValidateNever] // tránh validation đệ quy trên navigation
        public ApplicationUser ApplicationUser { get; set; } = default!;

        // ====== Thông tin thời gian ======
        /// <summary>Ngày tạo đơn</summary>
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        /// <summary>Thời điểm thanh toán thành công (nếu có)</summary>
        public DateTime? PaidAt { get; set; }

        // ====== Tổng tiền & khuyến mãi ======
        /// <summary>Tổng tiền hàng trước giảm/ship</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        /// <summary>Mã giảm giá (nếu có)</summary>
        [MaxLength(50)]
        public string? CouponCode { get; set; }

        /// <summary>Số tiền giảm từ coupon/khuyến mãi</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        // ====== Thanh toán & phương thức ======
        /// <summary>Phương thức thanh toán: "COD", "VNPAY", "MOMO", v.v.</summary>
        [MaxLength(40)]
        public string? PaymentMethod { get; set; }

        /// <summary>Mã giao dịch cổng thanh toán (nếu có)</summary>
        [MaxLength(100)]
        public string? PaymentRef { get; set; }

        // ====== Trạng thái xử lý đơn ======
        /// <summary>
        /// Trạng thái nghiệp vụ của đơn:
        /// "Chờ xác nhận" | "Đã xác nhận" | "Đã hủy" | "Hoàn tất" ...
        /// </summary>
        [MaxLength(40)]
        public string Status { get; set; } = "Chờ xác nhận";

        // ====== Giao vận (shipping) ======
        /// <summary>Trạng thái giao: "Pending" | "Packing" | "Transit" | "Delivered" | "Failed" | "Returned"</summary>
        [MaxLength(30)]
        public string ShippingStatus { get; set; } = "Pending";

        /// <summary>Phí vận chuyển áp dụng cho đơn</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingFee { get; set; } = 0;

        /// <summary>Đơn này có yêu cầu giao hàng hay không (dịch vụ số có thể false)</summary>
        public bool RequiresShipping { get; set; } = true;

        // ====== Thông tin khách/địa chỉ (giữ trường cũ và thêm trường mới) ======

        /// <summary>Họ tên khách (trường cũ bạn đã dùng)</summary>
        [MaxLength(200)]
        public string? CustomerName { get; set; }

        /// <summary>Số điện thoại khách (trường cũ bạn đã dùng)</summary>
        [MaxLength(50)]
        public string? PhoneNumber { get; set; }

        /// <summary>Địa chỉ dạng chuỗi đầy đủ (trường cũ bạn đã dùng)</summary>
        [MaxLength(400)]
        public string ShippingAddress { get; set; } = string.Empty;

        // --- Khuyến nghị: dùng các trường tách nhỏ để phục vụ hãng vận chuyển & báo giá ---
        /// <summary>Tên người nhận (mặc định = CustomerName)</summary>
        [MaxLength(200)]
        public string? ShipToName { get; set; }

        /// <summary>SĐT người nhận (mặc định = PhoneNumber)</summary>
        [MaxLength(50)]
        public string? ShipToPhone { get; set; }

        /// <summary>Địa chỉ chi tiết (số nhà/đường)</summary>
        [MaxLength(400)]
        public string? ShipToAddress { get; set; }

        /// <summary>Tỉnh/Thành phố</summary>
        [MaxLength(100)]
        public string? ShipToProvince { get; set; }

        /// <summary>Quận/Huyện</summary>
        [MaxLength(100)]
        public string? ShipToDistrict { get; set; }

        /// <summary>Phường/Xã</summary>
        [MaxLength(100)]
        public string? ShipToWard { get; set; }

        // ====== Ghi chú ======
        /// <summary>Ghi chú của khách/CSKH</summary>
        [MaxLength(500)]
        public string? Notes { get; set; }

        // ====== Navigation ======
        /// <summary>Chi tiết đơn</summary>
        [ValidateNever]
        public List<OrderDetail> OrderDetails { get; set; } = new();

        /// <summary>Danh sách lô giao (vận đơn). Cần lớp Shipment (đã tạo ở bước trước).</summary>
        [ValidateNever]
        public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    }

    // (Tuỳ chọn) Bạn có thể dùng hằng số để không sai chính tả khi set trạng thái
    public static class OrderStatuses
    {
        public const string ChoXacNhan = "Chờ xác nhận";
        public const string DaXacNhan = "Đã xác nhận";
        public const string DaHuy = "Đã hủy";
        public const string HoanTat = "Hoàn tất";
    }

    public static class ShippingStatuses
    {
        public const string Pending = "Pending";
        public const string Packing = "Packing";
        public const string Transit = "Transit";
        public const string Delivered = "Delivered";
        public const string Failed = "Failed";
        public const string Returned = "Returned";
    }
}
