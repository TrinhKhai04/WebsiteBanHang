using Microsoft.AspNetCore.Mvc;
using WebsiteBanHang.Models;
using WebsiteBanHang.Repository;
using WebsiteBanHang.ViewModels;

namespace WebsiteBanHang.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ApplicationDbContext _context;

        public ProductController(IProductRepository productRepository, ICategoryRepository categoryRepository, ApplicationDbContext context)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, string? sort, int? categoryId, int? brandId, int page = 1)
        {
            int pageSize = 6;

            // 🟢 Lấy toàn bộ sản phẩm
            var products = await _productRepository.GetAllAsync();

            // 🟢 Load variants (nếu có)
            foreach (var product in products)
            {
                product.Variants = _context.ProductVariants
                    .Where(v => v.ProductId == product.Id)
                    .ToList();
            }

            // 🟢 Lọc theo danh mục
            if (categoryId.HasValue)
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();

            // 🟢 Lọc theo nhà xuất bản (brand)
            if (brandId.HasValue)
                products = products.Where(p => p.BrandId == brandId.Value).ToList();

            // 🟢 Tìm kiếm theo tên sản phẩm
            if (!string.IsNullOrEmpty(search))
            {
                products = products
                    .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // 🟢 Sắp xếp theo lựa chọn
            products = sort switch
            {
                "price_asc" => products.OrderBy(p => p.Price).ToList(),
                "price_desc" => products.OrderByDescending(p => p.Price).ToList(),
                "oldest" => products.OrderBy(p => p.Id).ToList(),
                _ => products.OrderByDescending(p => p.Id).ToList() // mặc định: mới nhất
            };

            // 🟢 Phân trang
            int totalRecords = products.Count();
            var pagedProducts = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // 🟢 Lấy danh sách danh mục & nhà xuất bản
            var categories = _context.Categories.ToList();
            var brands = _context.Brands.ToList();

            // 🟢 Gửi danh sách & ID đang chọn sang ViewBag để highlight
            ViewBag.Categories = categories;
            ViewBag.Brands = brands;
            ViewBag.CurrentCategoryId = categoryId;
            ViewBag.CurrentBrandId = brandId;
            ViewBag.Sliders = _context.Sliders.ToList();

            // 🟢 Gộp ViewModel
            var viewModel = new ProductListViewModel
            {
                Products = pagedProducts,
                SearchTerm = search,
                PageNumber = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Sort = sort,
                CategoryId = categoryId,
                BrandId = brandId
            };

            // 🟢 Trả về view
            return View(viewModel);
        }

        public async Task<IActionResult> Display(int id)
        {
            var product = await _productRepository.GetByIdWithVariantsAsync(id);
            if (product == null) return NotFound();

            var related = await _productRepository.GetRelatedProducts(product);

            var viewModel = new ProductDetailViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Category = product.Category,
                Brand = product.Brand,
                Variants = product.Variants ?? new List<ProductVariant>(),
                Images = product.Images ?? new List<ProductImage>(),
                RelatedProducts = related ?? new List<Product>()
            };

            return View(viewModel);
        }
    }
}
