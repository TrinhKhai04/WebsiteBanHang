using WebsiteBanHang.Models;

namespace WebsiteBanHang.ViewModels
{
    public class CouponListViewModel : Paginate<Coupon>
    {
        public string? SearchTerm { get; set; }
    }
}
