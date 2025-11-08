using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanHang.Models;

namespace WebsiteBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class CarriersController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CarriersController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Admin/Carriers
        public async Task<IActionResult> Index()
        {
            var carriers = await _db.Carriers
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View(carriers);
        }

        // GET: /Admin/Carriers/Create
        public IActionResult Create()
        {
            return View(new Carrier());
        }

        // POST: /Admin/Carriers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Carrier model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.CreatedAt = DateTime.UtcNow;
            _db.Carriers.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Thêm hãng vận chuyển thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Carriers/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var carrier = await _db.Carriers.FindAsync(id);
            if (carrier == null)
                return NotFound();
            return View(carrier);
        }

        // POST: /Admin/Carriers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Carrier model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var existing = await _db.Carriers.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Code = model.Code;
            existing.Name = model.Name;
            existing.IsActive = model.IsActive;
            existing.ApiBaseUrl = model.ApiBaseUrl;
            existing.ApiKey = model.ApiKey;
            existing.UpdatedAt = DateTime.UtcNow;

            _db.Update(existing);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Cập nhật hãng vận chuyển thành công!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Carriers/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var carrier = await _db.Carriers.FindAsync(id);
            if (carrier == null)
                return NotFound();

            _db.Carriers.Remove(carrier);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Đã xóa hãng vận chuyển!";
            return RedirectToAction(nameof(Index));
        }
    }
}
