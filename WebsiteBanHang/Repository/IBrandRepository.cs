using WebsiteBanHang.Models;
using WebsiteBanHang.ViewModels;
namespace WebsiteBanHang.Repository
{
    public interface IBrandRepository
    {
        Task<IEnumerable<Brand>> GetAllAsync();
        Task<Brand?> GetByIdAsync(int id);
        Task AddAsync(Brand brand);
        Task UpdateAsync(Brand brand);
        Task DeleteAsync(int id);
        Task<BrandListViewModel> GetPagedBrandsAsync(string? search, int page, int pageSize);
    }
}
