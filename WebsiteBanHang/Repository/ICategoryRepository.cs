using WebsiteBanHang.Models;
using WebsiteBanHang.ViewModels;

namespace WebsiteBanHang.Repository
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(int id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);

        // ✅ Thêm phương thức mới hỗ trợ phân trang + tìm kiếm
        Task<CategoryListViewModel> GetPagedCategoriesAsync(string? search, int page, int pageSize);
    }
}
