public class ShipmentCreateVM
{
    public int OrderId { get; set; }
    public int? CarrierId { get; set; }

    public string? ToName { get; set; }
    public string? ToPhone { get; set; }
    public string? ToAddress { get; set; }
    public string? ToProvince { get; set; }
    public string? ToDistrict { get; set; }
    public string? ToWard { get; set; }

    public int WeightGram { get; set; }
    public int? LengthCm { get; set; }
    public int? WidthCm { get; set; }
    public int? HeightCm { get; set; }

    public decimal CodAmount { get; set; }
    public decimal ShippingFee { get; set; }

    public List<ItemLine> Items { get; set; } = new();
    public class ItemLine
    {
        public int OrderDetailId { get; set; }
        public string Name { get; set; } = default!;
        public int MaxQty { get; set; }
        public int Qty { get; set; }
    }
}
