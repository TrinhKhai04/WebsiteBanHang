using WebsiteBanHang.Models;

namespace WebsiteBanHang.ViewModels
{
    public class OrderListViewModel : Paginate<Order>
    {
        public string? SearchTerm { get; set; }
    }
}
