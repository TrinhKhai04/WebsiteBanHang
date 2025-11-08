public class ShipmentListItemVM
{
    public long Id { get; set; }
    public int OrderId { get; set; }
    public string Customer { get; set; } = default!;
    public string? CarrierName { get; set; }
    public string Status { get; set; } = default!;
    public decimal ShippingFee { get; set; }
    public decimal CodAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}
