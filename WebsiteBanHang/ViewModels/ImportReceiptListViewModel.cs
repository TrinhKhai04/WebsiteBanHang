using WebsiteBanHang.Models;

namespace WebsiteBanHang.ViewModels
{
    public class ImportReceiptListViewModel : Paginate<ImportReceipt>
    {
        public string? SearchTerm { get; set; }
    }
}
