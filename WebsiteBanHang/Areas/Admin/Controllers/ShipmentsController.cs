using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanHang.Models;
using WebsiteBanHang.Services;   // IGeocodeService, IRouteService

namespace WebsiteBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class ShipmentsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IGeocodeService _geo;
        private readonly IConfiguration _config;

        public ShipmentsController(
            ApplicationDbContext db,
            IGeocodeService geo,
            IConfiguration config)
        {
            _db = db;
            _geo = geo;
            _config = config;
        }

        // ===== Helper: tính phí ship theo cân nặng/kích thước/hãng =====
        private decimal CalcShippingFee(ShipmentCreateVM vm, string carrierCode)
        {
            carrierCode = (carrierCode ?? "INHOUSE").ToUpperInvariant();

            decimal baseFee = carrierCode switch
            {
                "GHN" => 25000m,
                "GHTK" => 23000m,
                "VNPOST" => 22000m,
                _ => 20000m
            };

            var weight = vm.WeightGram <= 0 ? 200 : vm.WeightGram;
            var blocks = (int)Math.Ceiling(weight / 500m);
            decimal weightFee = blocks * 8000m;

            var L = vm.LengthCm <= 0 ? 20 : vm.LengthCm;
            var W = vm.WidthCm <= 0 ? 15 : vm.WidthCm;
            var H = vm.HeightCm <= 0 ? 5 : vm.HeightCm;
            var vol = L * W * H;
            decimal bulkyFee = vol > 10000 ? 10000m : 0m;

            var prov = (vm.ToProvince ?? "").ToLowerInvariant();
            decimal remoteFee = (prov.Contains("hà giang") || prov.Contains("cà mau") || prov.Contains("ca mau")) ? 15000m : 0m;

            var total = baseFee + weightFee + bulkyFee + remoteFee;
            if (total < 15000m) total = 15000m;
            if (total > 150000m) total = 150000m;
            return total;
        }

        // ====================== LIST ======================
        public async Task<IActionResult> Index(string? status, int page = 1, int pageSize = 12)
        {
            var q = _db.Shipments.AsNoTracking()
                .Include(s => s.Order)
                .Include(s => s.Carrier)
                .OrderByDescending(s => s.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(s => s.Status == status);

            var total = await q.CountAsync();
            var items = await q.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(s => new ShipmentListItemVM
                {
                    Id = s.Id,
                    OrderId = s.OrderId,
                    Customer = s.ToName ?? s.Order.CustomerName,
                    CarrierName = s.Carrier != null ? s.Carrier.Name : "In-house",
                    Status = s.Status,
                    ShippingFee = s.ShippingFee,
                    CodAmount = s.CodAmount,
                    CreatedAt = s.CreatedAt
                }).ToListAsync();

            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Status = status;
            return View(items);
        }

        // ====================== CREATE (GET) ======================
        public async Task<IActionResult> Create(int id)
        {
            var order = await _db.Orders
                .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) return NotFound();

            var vm = new ShipmentCreateVM
            {
                OrderId = order.Id,
                ToName = order.CustomerName,
                ToPhone = order.PhoneNumber,
                ToAddress = order.ShippingAddress,
                ToProvince = null,
                ToDistrict = null,
                ToWard = null,
                CodAmount = 0m,
                ShippingFee = 0m,
                Items = order.OrderDetails.Select(d => new ShipmentCreateVM.ItemLine
                {
                    OrderDetailId = d.Id,
                    Name = d.Product.Name,
                    MaxQty = d.Quantity,
                    Qty = d.Quantity
                }).ToList()
            };

            ViewBag.Carriers = await _db.Carriers.Where(c => c.IsActive).ToListAsync();
            return View(vm);
        }

        // ====================== CREATE (POST) ======================
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShipmentCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Carriers = await _db.Carriers.Where(c => c.IsActive).ToListAsync();
                return View(vm);
            }

            vm.Items ??= new();
            foreach (var it in vm.Items)
            {
                if (it.Qty < 0) it.Qty = 0;
                if (it.Qty > it.MaxQty) it.Qty = it.MaxQty;
            }
            if (vm.Items.Sum(x => x.Qty) == 0)
            {
                ModelState.AddModelError(string.Empty, "Chọn ít nhất 1 mặt hàng để giao.");
                ViewBag.Carriers = await _db.Carriers.Where(c => c.IsActive).ToListAsync();
                return View(vm);
            }

            var carrier = await _db.Carriers.FindAsync(vm.CarrierId);
            var carrierCode = (carrier?.Code ?? "INHOUSE").ToUpper();
            if (vm.WeightGram <= 0) vm.WeightGram = 200;
            var computedShipFee = CalcShippingFee(vm, carrierCode);
            var finalShipFee = (vm.ShippingFee <= 0) ? computedShipFee : vm.ShippingFee;

            var ship = new Shipment
            {
                OrderId = vm.OrderId,
                CarrierId = vm.CarrierId,
                ToName = vm.ToName,
                ToPhone = vm.ToPhone,
                ToAddress = vm.ToAddress,
                ToProvince = vm.ToProvince,
                ToDistrict = vm.ToDistrict,
                ToWard = vm.ToWard,
                WeightGram = vm.WeightGram,
                LengthCm = vm.LengthCm,
                WidthCm = vm.WidthCm,
                HeightCm = vm.HeightCm,
                CodAmount = vm.CodAmount,
                ShippingFee = finalShipFee,
                Status = "Packing",
                CreatedAt = DateTime.UtcNow,
                TrackingCode = $"{carrierCode}-{vm.OrderId}-{DateTime.UtcNow:yyyyMMdd-HHmmss}"
            };

            // Tọa độ kho + người nhận
            ship.FromLat = _config.GetValue<double?>("Warehouse:Lat");
            ship.FromLng = _config.GetValue<double?>("Warehouse:Lng");
            try
            {
                var addressToGeocode = string.Join(", ",
                    new[] { vm.ToAddress, vm.ToWard, vm.ToDistrict, vm.ToProvince }
                    .Where(s => !string.IsNullOrWhiteSpace(s)));

                var toLatLng = await _geo.GeocodeAsync(addressToGeocode);

                if (toLatLng.lat is double lat && toLatLng.lng is double lng)
                {
                    ship.ToLat = lat;
                    ship.ToLng = lng;
                }
            }
            catch { /* bỏ qua lỗi geocode */ }

            _db.Shipments.Add(ship);
            await _db.SaveChangesAsync();

            foreach (var it in vm.Items.Where(x => x.Qty > 0))
            {
                _db.ShipmentItems.Add(new ShipmentItem
                {
                    ShipmentId = ship.Id,
                    OrderDetailId = it.OrderDetailId,
                    Quantity = it.Qty
                });
            }

            var chosenDetailIds = vm.Items.Where(x => x.Qty > 0).Select(x => x.OrderDetailId).ToList();
            var details = await _db.OrderDetails
                .Include(d => d.Product)
                .Where(d => chosenDetailIds.Contains(d.Id))
                .ToListAsync();

            foreach (var d in details)
            {
                var qty = vm.Items.First(x => x.OrderDetailId == d.Id).Qty;
                if (d.Product != null)
                {
                    var newStock = Math.Max(0, d.Product.Stock - qty);
                    d.Product.Stock = newStock;
                    _db.Products.Update(d.Product);
                }
            }

            _db.ShipmentEvents.Add(new ShipmentEvent
            {
                ShipmentId = ship.Id,
                Status = "Packing",
                Note = $"Tạo vận đơn - phí ship: {finalShipFee:N0}đ",
                EventTime = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            TempData["Success"] = $"Tạo vận đơn thành công. Phí ship: {finalShipFee:N0}đ";
            return RedirectToAction(nameof(Details), new { id = ship.Id });
        }

        // ====================== DETAILS ======================
        public async Task<IActionResult> Details(long id)
        {
            var ship = await _db.Shipments
                .Include(s => s.Order)
                .Include(s => s.Carrier)
                .Include(s => s.Items).ThenInclude(i => i.OrderDetail).ThenInclude(od => od.Product)
                .Include(s => s.Events)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (ship == null) return NotFound();
            return View(ship);
        }

        // ====================== PACKING SLIP ======================
        public async Task<IActionResult> PackingSlip(long id)
        {
            var ship = await _db.Shipments
                .Include(s => s.Items).ThenInclude(i => i.OrderDetail).ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (ship == null) return NotFound();
            return View(ship);
        }

        // ====================== UPDATE STATUS ======================
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(long id, string status)
        {
            var ship = await _db.Shipments.FindAsync(id);
            if (ship == null) return NotFound();

            ship.Status = status;
            ship.UpdatedAt = DateTime.UtcNow;

            _db.ShipmentEvents.Add(new ShipmentEvent
            {
                ShipmentId = id,
                Status = status,
                Note = "Manual",
                EventTime = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        // ====================== ROUTING (OpenRouteService) ======================
        // GET: /Admin/Shipments/Route?id=123
        [HttpGet]
        [ResponseCache(NoStore = true, Duration = 0)]
        public async Task<IActionResult> Route(long id, [FromServices] IRouteService routeSvc)
        {
            var s = await _db.Shipments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (s == null) return NotFound("Shipment not found.");

            if (!(s.FromLat.HasValue && s.FromLng.HasValue && s.ToLat.HasValue && s.ToLng.HasValue))
                return BadRequest("Missing coordinates.");

            try
            {
                var r = await routeSvc.GetDrivingRouteAsync(
                    s.FromLat!.Value, s.FromLng!.Value,
                    s.ToLat!.Value, s.ToLng!.Value);

                // Lưu distance/ETA nếu khác biệt đáng kể
                var needUpdate = (!s.RouteDistanceKm.HasValue || !s.RouteEtaMin.HasValue) ||
                                 Math.Abs((s.RouteDistanceKm ?? 0) - r.DistanceKm) > 0.1;
                if (needUpdate)
                {
                    var sUpd = await _db.Shipments.FirstAsync(x => x.Id == id);
                    sUpd.RouteDistanceKm = r.DistanceKm;
                    sUpd.RouteEtaMin = r.DurationMin;
                    await _db.SaveChangesAsync();
                }

                return Json(new
                {
                    distanceKm = r.DistanceKm,
                    durationMin = r.DurationMin,
                    path = r.Path.Select(p => new[] { p.lat, p.lng })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(502, $"Route service error: {ex.Message}");
            }
        }

        // POST: /Admin/Shipments/RecalcRoute/123  (tính lại & lưu vào DB)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecalcRoute(long id, [FromServices] IRouteService routeSvc)
        {
            var s = await _db.Shipments.FirstOrDefaultAsync(x => x.Id == id);
            if (s == null) return NotFound();

            if (!(s.FromLat.HasValue && s.FromLng.HasValue && s.ToLat.HasValue && s.ToLng.HasValue))
            {
                TempData["Error"] = "Thiếu toạ độ kho hoặc người nhận.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var r = await routeSvc.GetDrivingRouteAsync(
                s.FromLat!.Value, s.FromLng!.Value,
                s.ToLat!.Value, s.ToLng!.Value);

            s.RouteDistanceKm = r.DistanceKm;
            s.RouteEtaMin = r.DurationMin;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Cập nhật lộ trình: ~{r.DistanceKm:0.0} km, ~{r.DurationMin} phút.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
