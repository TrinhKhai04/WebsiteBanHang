using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebsiteBanHang.Models;

public class ShipmentItem
{
    public long Id { get; set; }

    // ---- Liên kết ----
    public long ShipmentId { get; set; }
    public Shipment Shipment { get; set; } = default!;

    public int OrderDetailId { get; set; }
    public OrderDetail OrderDetail { get; set; } = default!;

    // ---- Snapshot hiển thị trên vận đơn ----
    [MaxLength(200)]
    public string ProductName { get; set; } = string.Empty;   // chụp tên SP tại thời điểm tạo vận đơn

    public int Quantity { get; set; } = 1;

    // Lưu đơn giá để không lệ thuộc thay đổi giá sau này
    public decimal UnitPrice { get; set; }                    // decimal(18,2)

    // Tổng tiền dòng (không bắt buộc lưu DB; có thể tính từ Quantity * UnitPrice)
    [NotMapped]
    public decimal LineTotal => decimal.Round(UnitPrice * Quantity, 2);
}
