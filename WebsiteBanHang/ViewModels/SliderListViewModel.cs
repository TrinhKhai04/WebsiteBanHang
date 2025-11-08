using WebsiteBanHang.Models;

namespace WebsiteBanHang.ViewModels
{
    public class SliderListViewModel : Paginate<Slider>
    {
        public string? SearchTerm { get; set; }
    }
}
