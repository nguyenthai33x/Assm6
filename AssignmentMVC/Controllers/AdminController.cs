using AssignmentMVC.Models;
using AssignmentMVC.MVCModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;

namespace AssignmentMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;
        public AdminController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiBaseUrl = configuration["API:BaseUrl"] ?? throw new InvalidOperationException("API Base URL is not configured.");
            _httpClient.BaseAddress = new Uri(_apiBaseUrl);

        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AdminIndex()
        {
            return View();
        }
        [HttpGet]
        public IActionResult RegisterStaff()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RegisterStaff(RegisterModel model)
        {
            var token = HttpContext.Session.GetString("AccessToken");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }
            Console.WriteLine("🔹 Bắt đầu xử lý đăng ký");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("❌ ModelState không hợp lệ");
                return View(model);
            }

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                Console.WriteLine($"🔍 _apiBaseUrl: {_apiBaseUrl}");
                Console.WriteLine($"Gửi request đến API: {_apiBaseUrl}/account/register-staff");

                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/account/register-staff", content);
                var jsonResult = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Nhận response từ API: {response}");
                Console.WriteLine($"API trả về: {jsonResult}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("✅ Đăng ký thành công");
                    ViewData["Register-staffSuccess"] = "Đăng ký thành công!";

                    return View(model); 
                }
                else
                {
                    try
                    {
                        var errorResponse = JsonConvert.DeserializeObject<dynamic>(jsonResult);
                        string errorMessage = errorResponse?.Message ?? "Đăng ký thất bại.";
                        string errorCode = errorResponse?.Code ?? "UNKNOWN_ERROR";
                        Console.WriteLine(jsonResult);
                        Console.WriteLine($"Lỗi API: {errorMessage} (Mã lỗi: {errorCode})");

                        switch (errorCode)
                        {
                            case "EMAIL_ALREADY_EXISTS":
                                ModelState.AddModelError("EmailError", "Email này đã được sử dụng.");
                                break;
                            case "USERNAME_TAKEN":
                                ModelState.AddModelError("UsernameError", "Tên người dùng đã tồn tại.");
                                break;
                            case "WEAK_PASSWORD":
                                ModelState.AddModelError("PasswordError", "Mật khẩu quá yếu. Vui lòng chọn mật khẩu mạnh hơn.");
                                break;
                            default:
                                ModelState.AddModelError("GeneralError", errorMessage);
                                break;
                        }
                    }
                    catch (JsonException)
                    {
                        ModelState.AddModelError("GeneralError", "Lỗi hệ thống. Vui lòng thử lại.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi xảy ra: {ex.Message}");
                ModelState.AddModelError("ServerError", "Đã có lỗi xảy ra. Vui lòng thử lại.");
            }

            return View(model);
        }
        private async Task<List<NguoiDungDTO>> GetNguoiDungFromApi(string apiUrl)
        {
            var token = HttpContext.Session.GetString("AccessToken");
            if (string.IsNullOrEmpty(token))
            {
                TempData["ErrorMessage"] = "Bạn chưa đăng nhập!";
                return new List<NguoiDungDTO>();
            }

            using (var request = new HttpRequestMessage(HttpMethod.Get, apiUrl))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var response = await _httpClient.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    return JsonConvert.DeserializeObject<List<NguoiDungDTO>>(await response.Content.ReadAsStringAsync());
                }
            }
            return new List<NguoiDungDTO>();
        }
        [HttpGet]
        public async Task<IActionResult> TatCaNhanVien()
        {
            var data = await GetNguoiDungFromApi("/api/account/TatCaNhanVien");
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> TatCaKhachHang()
        {
            var data = await GetNguoiDungFromApi("/api/account/TatCaKhachHang");
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> TatCaNhanVienBanHang()
        {
            var data = await GetNguoiDungFromApi("/api/account/TatCaNhanVienBanHang");
            return View(data);
        }

        private async Task<string> GetApiResponse(string endpoint)
        {
            var token = HttpContext.Session.GetString("AccessToken");
            if (string.IsNullOrEmpty(token))
            {
                return null; // Không có token, trả về null để xử lý Unauthorized
            }

            using (var request = new HttpRequestMessage(HttpMethod.Get, _apiBaseUrl + endpoint))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json")); // Đảm bảo API nhận JSON

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode) return null;

                return await response.Content.ReadAsStringAsync();
            }
        }

        public async Task<IActionResult> TongDoanhThu()
        {
            var json = await GetApiResponse("/account/tong-doanh-thu");
            if (json == null) return Unauthorized();

            var data = JsonConvert.DeserializeObject<dynamic>(json);

            string doanhThu = data.tongDoanhThu != null ? data.tongDoanhThu.ToString() : "0 VND";

            ViewBag.TongDoanhThu = doanhThu;
            Console.WriteLine("ViewBag.TongDoanhThu: " + ViewBag.TongDoanhThu);
            return View();
        }


        public async Task<IActionResult> TongDoanhThuTheoMon()
        {
            var json = await GetApiResponse("/account/tong-doanh-thu-theo-mon");
            Console.WriteLine("Dữ liệu API trả về: " + json);

            if (json == null) return Unauthorized();

            var data = JsonConvert.DeserializeObject<List<object>>(json); // Chuyển về List<object>
            Console.WriteLine("Dữ liệu sau khi Deserialize: " + JsonConvert.SerializeObject(data));

            ViewBag.Data = data;
            return View();
        }



        public async Task<IActionResult> DoanhThuCaoNhat()
        {
            var json = await GetApiResponse("/account/doanh-thu-cao-nhat");
            if (json == null) return Unauthorized();

            var data = JsonConvert.DeserializeObject<JObject>(json); 
            ViewBag.Data = data;
            return View();
        }


        public async Task<IActionResult> DoanhThuThapNhat()
        {
            var json = await GetApiResponse("/account/doanh-thu-thap-nhat");
            if (json == null) return Unauthorized();

            var data = JsonConvert.DeserializeObject<JObject>(json);
            ViewBag.Data = data;
            return View();
        }


        private async Task<bool> CapNhatTrangThaiNguoiDung(string maNguoiDung, bool trangThai)
        {
            var token = HttpContext.Session.GetString("AccessToken");
            if (string.IsNullOrEmpty(token))
            {
                TempData["ErrorMessage"] = "Bạn chưa đăng nhập!";
                return false;
            }

            var url = "/api/account/CapNhatTrangThai";
            var data = new { MaNguoiDung = maNguoiDung, TrangThai = trangThai };
            var jsonData = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");

            using (var request = new HttpRequestMessage(HttpMethod.Put, url))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Content = jsonData;
                Console.WriteLine(jsonData);
                var response = await _httpClient.SendAsync(request);
                return response.IsSuccessStatusCode;
            }
        }
        [HttpPost]
        public async Task<IActionResult> CapNhatTrangThai(string maNguoiDung, NguoiDungDTO userStatus)
        {
            Console.WriteLine("MÃ NGƯỜI DÙNG CỦA TAOOOOOOOOOOOOO" + maNguoiDung);
            var user = await GetNguoiDungFromApi($"/api/account/{maNguoiDung}");
            if (user == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy người dùng!";
                return RedirectToAction("TatCaNhanVien");
                
            }
            bool newStatus = !userStatus.TrangThai;
            

            var success = await CapNhatTrangThaiNguoiDung(maNguoiDung, newStatus);

            if (success)
            {
                TempData["SuccessMessage"] = "Cập nhật trạng thái thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Cập nhật trạng thái thất bại!";
            }

            return RedirectToAction("TatCaNhanVien");
        }


    }
}
