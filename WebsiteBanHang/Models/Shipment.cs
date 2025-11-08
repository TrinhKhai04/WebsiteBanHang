using System.ComponentModel.DataAnnotations;
using WebsiteBanHang.Models;

public class Shipment
{
    public long Id { get; set; }

    // ---- Liên kết đơn hàng + hãng VC ----
    public int OrderId { get; set; }
    public Order Order { get; set; } = default!;

    public int? CarrierId { get; set; }
    public Carrier? Carrier { get; set; }

    // ---- Mã / nhãn vận đơn ----
    [MaxLength(100)] public string? TrackingCode { get; set; }     // mã vận đơn
    [MaxLength(400)] public string? LabelUrl { get; set; }          // link nhãn (nếu in từ API)

    // ---- Người gửi (kho) ----
    public string? FromName { get; set; }
    public string? FromPhone { get; set; }
    public string? FromAddress { get; set; }
    public double? FromLat { get; set; }                            // 🗺 tọa độ kho
    public double? FromLng { get; set; }

    // ---- Người nhận ----
    public string? ToName { get; set; }
    public string? ToPhone { get; set; }
    public string? ToAddress { get; set; }
    public string? ToProvince { get; set; }
    public string? ToDistrict { get; set; }
    public string? ToWard { get; set; }
    public double? ToLat { get; set; }                              // 🗺 tọa độ khách
    public double? ToLng { get; set; }

    // ---- Quy cách kiện hàng ----
    public int WeightGram { get; set; }
    public int? LengthCm { get; set; }
    public int? WidthCm { get; set; }
    public int? HeightCm { get; set; }

    // ---- Chi phí ----
    public decimal ShippingFee { get; set; }                        // decimal(18,2)
    public decimal CodAmount { get; set; }                        // decimal(18,2)

    // ---- Trạng thái / thời gian ----
    [MaxLength(40)] public string Status { get; set; } = "Packing";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // ---- Ghi chú + lộ trình (optional) ----
    [MaxLength(400)] public string? Notes { get; set; }
    public double? RouteDistanceKm { get; set; }                    // quãng đường ước lượng
    public int? RouteEtaMin { get; set; }                    // thời gian ước lượng (phút)

    // ---- Chi tiết & nhật ký ----
    public ICollection<ShipmentItem> Items { get; set; } = new List<ShipmentItem>();
    public ICollection<ShipmentEvent> Events { get; set; } = new List<ShipmentEvent>();
}
