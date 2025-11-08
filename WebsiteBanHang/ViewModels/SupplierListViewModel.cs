using WebsiteBanHang.Models;

namespace WebsiteBanHang.ViewModels
{
    public class SupplierListViewModel : Paginate<Supplier>
    {
        public string? SearchTerm { get; set; }
    }
}
