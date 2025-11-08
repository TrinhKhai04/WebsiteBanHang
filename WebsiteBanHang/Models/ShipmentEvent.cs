using System.ComponentModel.DataAnnotations;

public class ShipmentEvent
{
    public long Id { get; set; }
    public long ShipmentId { get; set; }
    public Shipment Shipment { get; set; } = default!;
    public DateTime EventTime { get; set; } = DateTime.UtcNow;
    [MaxLength(30)] public string Status { get; set; } = "Packing";
    [MaxLength(400)] public string? Note { get; set; }
    public string? RawPayload { get; set; }
}
