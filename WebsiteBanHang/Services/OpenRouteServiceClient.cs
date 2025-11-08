using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace WebsiteBanHang.Services
{
    public interface IRouteService
    {
        Task<RouteResult> GetDrivingRouteAsync(
            double fromLat, double fromLng,
            double toLat, double toLng,
            CancellationToken ct = default);
    }

    public sealed class RouteResult
    {
        public List<(double lat, double lng)> Path { get; set; } = new();
        public double DistanceKm { get; set; }
        public int DurationMin { get; set; }
    }

    // public sealed class OpenRouteServiceOptions { public string ApiKey { get; set; } = ""; }

    public sealed class OpenRouteServiceClient : IRouteService
    {
        private readonly HttpClient _http;
        private readonly OpenRouteServiceOptions _opt;

        public OpenRouteServiceClient(HttpClient http, IOptions<OpenRouteServiceOptions> opt)
        {
            _http = http;
            _opt = opt.Value;
            _http.Timeout = TimeSpan.FromSeconds(12);
        }

        public async Task<RouteResult> GetDrivingRouteAsync(
            double fromLat, double fromLng,
            double toLat, double toLng,
            CancellationToken ct = default)
        {
            var key = (_opt.ApiKey ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(key))
                throw new InvalidOperationException("OpenRouteService API key is missing. Set OpenRouteService:ApiKey.");

            // ORS expects [lon, lat]
            var payload = new
            {
                coordinates = new[]
                {
                    new[] { fromLng, fromLat },
                    new[] { toLng,   toLat   }
                },
                instructions = false,
                geometry = true
            };

            // Dùng query param api_key (không đặt header Authorization)
            var url = $"https://api.openrouteservice.org/v2/directions/driving-car?api_key={Uri.EscapeDataString(key)}";

            using var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
            req.Headers.TryAddWithoutValidation("Accept", "application/json");

            using var resp = await _http.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync(ct);
                var msg =
                    resp.StatusCode == System.Net.HttpStatusCode.Unauthorized ? "Invalid ORS API key (401)." :
                    resp.StatusCode == System.Net.HttpStatusCode.Forbidden ? "Forbidden (403) – check quota/permissions)." :
                    (int)resp.StatusCode == 429 ? "Rate limit (429) – too many requests." :
                    $"OpenRouteService error {(int)resp.StatusCode}: {body}";
                throw new HttpRequestException(msg);
            }

            using var stream = await resp.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            var root = doc.RootElement;

            JsonElement summaryEl;
            List<(double lat, double lng)> path;

            // ===== Trường hợp 1: GeoJSON FeatureCollection =====
            if (root.TryGetProperty("features", out var featuresEl) &&
                featuresEl.ValueKind == JsonValueKind.Array &&
                featuresEl.GetArrayLength() > 0)
            {
                var feat = featuresEl[0];

                if (!feat.TryGetProperty("properties", out var propsEl) ||
                    !propsEl.TryGetProperty("summary", out summaryEl))
                    throw new HttpRequestException("ORS: summary not found in GeoJSON properties.");

                if (!feat.TryGetProperty("geometry", out var geomEl))
                    throw new HttpRequestException("ORS: geometry not found in GeoJSON feature.");

                if (geomEl.ValueKind == JsonValueKind.Object &&
                    geomEl.TryGetProperty("coordinates", out var coordsEl) &&
                    coordsEl.ValueKind == JsonValueKind.Array)
                {
                    path = new List<(double lat, double lng)>(coordsEl.GetArrayLength());
                    foreach (var c in coordsEl.EnumerateArray())
                        path.Add((c[1].GetDouble(), c[0].GetDouble())); // [lat,lng]
                }
                else if (geomEl.ValueKind == JsonValueKind.String)
                {
                    // GeoJSON hy hữu nhưng geometry lại là encoded string
                    var poly = geomEl.GetString()!;
                    var precision = DetectPrecision(root);
                    path = DecodePolyline(poly, precision);
                }
                else
                {
                    throw new HttpRequestException("ORS: Unsupported GeoJSON geometry.");
                }
            }
            // ===== Trường hợp 2: JSON thường (routes[]) =====
            else if (root.TryGetProperty("routes", out var routesEl) &&
                     routesEl.ValueKind == JsonValueKind.Array &&
                     routesEl.GetArrayLength() > 0)
            {
                var route0 = routesEl[0];

                if (!route0.TryGetProperty("summary", out summaryEl))
                    throw new HttpRequestException("ORS: summary not found in routes[0].");

                if (!route0.TryGetProperty("geometry", out var geomEl2))
                    throw new HttpRequestException("ORS: geometry not found in routes[0].");

                if (geomEl2.ValueKind == JsonValueKind.Object &&
                    geomEl2.TryGetProperty("coordinates", out var coordsEl2))
                {
                    path = new List<(double lat, double lng)>(coordsEl2.GetArrayLength());
                    foreach (var c in coordsEl2.EnumerateArray())
                        path.Add((c[1].GetDouble(), c[0].GetDouble()));
                }
                else if (geomEl2.ValueKind == JsonValueKind.String)
                {
                    var poly = geomEl2.GetString()!;
                    var precision = DetectPrecision(root);
                    path = DecodePolyline(poly, precision);
                }
                else
                {
                    throw new HttpRequestException("ORS: Unsupported routes[0].geometry.");
                }
            }
            else
            {
                var raw = root.ToString();
                throw new HttpRequestException("Unexpected ORS response. Body: " + raw);
            }

            return new RouteResult
            {
                Path = path,
                DistanceKm = Math.Round(summaryEl.GetProperty("distance").GetDouble() / 1000.0, 1),
                DurationMin = (int)Math.Round(summaryEl.GetProperty("duration").GetDouble() / 60.0)
            };
        }

        // ===== Helpers =====

        // Thử suy luận độ chính xác từ "geometry_format": encodedpolyline5/6 (nếu có). Mặc định 5.
        private static int DetectPrecision(JsonElement root)
        {
            if (root.TryGetProperty("metadata", out var meta) &&
                meta.TryGetProperty("query", out var query) &&
                query.TryGetProperty("geometry_format", out var fmtEl) &&
                fmtEl.ValueKind == JsonValueKind.String)
            {
                var s = fmtEl.GetString() ?? "";
                if (s.Contains("6")) return 6;
                if (s.Contains("5")) return 5;
            }
            // Một số response đặt trực tiếp ở root
            if (root.TryGetProperty("geometry_format", out var fmtEl2) &&
                fmtEl2.ValueKind == JsonValueKind.String)
            {
                var s = fmtEl2.GetString() ?? "";
                if (s.Contains("6")) return 6;
            }
            return 5;
        }

        // Giải mã Google Encoded Polyline (precision 5/6)
        private static List<(double lat, double lng)> DecodePolyline(string encoded, int precision)
        {
            int index = 0, len = encoded.Length;
            int lat = 0, lng = 0;
            var factor = Math.Pow(10, precision);
            var list = new List<(double lat, double lng)>();

            while (index < len)
            {
                int b, shift = 0, result = 0;
                do
                {
                    b = encoded[index++] - 63;
                    result |= (b & 0x1F) << shift;
                    shift += 5;
                } while (b >= 0x20);
                int dlat = ((result & 1) != 0 ? ~(result >> 1) : (result >> 1));
                lat += dlat;

                shift = 0; result = 0;
                do
                {
                    b = encoded[index++] - 63;
                    result |= (b & 0x1F) << shift;
                    shift += 5;
                } while (b >= 0x20);
                int dlng = ((result & 1) != 0 ? ~(result >> 1) : (result >> 1));
                lng += dlng;

                list.Add((lat / factor, lng / factor));
            }

            return list;
        }
    }
}
