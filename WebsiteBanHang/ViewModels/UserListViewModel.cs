using WebsiteBanHang.Models;

namespace WebsiteBanHang.ViewModels
{
    public class UserListViewModel : Paginate<ApplicationUser>
    {
        public string? SearchTerm { get; set; }
        public Dictionary<string, string> UserRoles { get; set; } = new();
    }
}
