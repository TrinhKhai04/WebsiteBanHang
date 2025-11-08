using WebsiteBanHang.Models;

namespace WebsiteBanHang.ViewModels
{
    public class BrandListViewModel : Paginate<Brand>
    {
        public string? SearchTerm { get; set; }
    }
}