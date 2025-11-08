using WebsiteBanHang.Models;

namespace WebsiteBanHang.ViewModels
{
    public class CategoryListViewModel : Paginate<Category>
    {
        public string? SearchTerm { get; set; }
    }
}
