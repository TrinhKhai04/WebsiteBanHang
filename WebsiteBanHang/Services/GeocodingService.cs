using System.Globalization;
using System.Text.Json;

namespace WebsiteBanHang.Services   // <— QUAN TRỌNG
{
    public interface IGeocodeService
    {
        Task<(double? lat, double? lng)> GeocodeAsync(string address);
        double HaversineKm(double lat1, double lon1, double lat2, double lon2);
    }

    public class GeocodeService : IGeocodeService
    {
        private readonly HttpClient _http = new();
        public GeocodeService()
        {
            _http.DefaultRequestHeaders.Add("User-Agent", "CSES-Store/1.0 (admin@cses.local)");
        }

        public async Task<(double? lat, double? lng)> GeocodeAsync(string address)
        {
            if (string.IsNullOrWhiteSpace(address)) return (null, null);
            var url = $"https://nominatim.openstreetmap.org/search?format=json&q={Uri.EscapeDataString(address)}&addressdetails=1&limit=1&countrycodes=vn";
            var json = await _http.GetStringAsync(url);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.GetArrayLength() == 0) return (null, null);

            var first = doc.RootElement[0];
            var lat = double.Parse(first.GetProperty("lat").GetString()!, CultureInfo.InvariantCulture);
            var lng = double.Parse(first.GetProperty("lon").GetString()!, CultureInfo.InvariantCulture);
            return (lat, lng);
        }

        public double HaversineKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371.0;
            double dLat = (lat2 - lat1) * Math.PI / 180.0;
            double dLon = (lon2 - lon1) * Math.PI / 180.0;
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }
    }
}
