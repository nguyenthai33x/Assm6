using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AssignmentMVC.Models;
using Newtonsoft.Json;
using AssignmentMVC.MVCModels;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AssignmentMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;

        public AccountController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiBaseUrl = configuration["API:BaseUrl"] ?? throw new InvalidOperationException("API Base URL is not configured.");

            // Thiết lập BaseAddress cho HttpClient
            _httpClient.BaseAddress = new Uri(_apiBaseUrl);
        }
        public IActionResult AdminIndex()
        {
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            Console.WriteLine("🔹 Bắt đầu xử lý đăng ký");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("❌ ModelState không hợp lệ");
                return View(model);
            }

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                Console.WriteLine($"Gửi request đến API: {_apiBaseUrl}/account/register");

                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/account/register", content);
                var jsonResult = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Nhận response từ API: {response}");
                Console.WriteLine($"API trả về: {jsonResult}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Đăng ký thành công, chuyển hướng đến trang đăng nhập");
                    return RedirectToAction("Login");
                }
                else
                {
                    var errorResponse = JsonConvert.DeserializeObject<dynamic>(jsonResult);
                    string errorMessage = errorResponse?.message ?? "Đăng ký thất bại.";
                    string errorCode = errorResponse?.code ?? "UNKNOWN_ERROR";

                    Console.WriteLine($" Lỗi API: {errorMessage} (Mã lỗi: {errorCode})");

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
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi xảy ra: {ex.Message}");
                ModelState.AddModelError("ServerError", "Đã có lỗi xảy ra. Vui lòng thử lại.");
            }

            return View(model);
        }

        public IActionResult Login()
        {
            Console.WriteLine("🔹 Login GET: Hiển thị trang đăng nhập");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
                Console.WriteLine($"Gửi request đến API: account/login");

                var response = await _httpClient.PostAsync($"{_apiBaseUrl}/account/login", content);
                var jsonResult = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Nhận response từ API: {response}");
                Console.WriteLine($"API trả về: {jsonResult}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<dynamic>(jsonResult);
                    string token = result.token;
                    HttpContext.Session.SetString("AccessToken", token);

                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(token);
                    var roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
                    string userRole = roleClaim?.Value ?? "Customer"; 

                    Console.WriteLine($"Vai trò người dùng: {userRole}");

                    return userRole switch
                    {
                        "Administrator" => RedirectToAction("AdminIndex", "Admin"),
                        "Staff" => RedirectToAction("StaffIndex", "Staff"),
                        _ => RedirectToAction("MonAn", "Customer"),
                    };
                }
                else
                {
                    var errorResponse = JsonConvert.DeserializeObject<dynamic>(jsonResult);
                    string errorMessage = errorResponse?.message ?? "Đăng nhập thất bại.";
                    string errorCode = errorResponse?.code ?? "UNKNOWN_ERROR";

                    Console.WriteLine($"Lỗi API: {errorMessage} (Mã lỗi: {errorCode})");

                    switch (errorCode)
                    {
                        case "INVALID_CREDENTIALS":
                            ModelState.AddModelError("LoginError", "Sai email hoặc mật khẩu.");
                            break;
                        case "ACCOUNT_LOCKED":
                            ModelState.AddModelError("AccountLocked", "Tài khoản của bạn đã bị khóa.");
                            break;
                        case "ACCOUNT_NOT_CONFIRMED":
                            ModelState.AddModelError("AccountNotConfirmed", "Vui lòng xác nhận email trước khi đăng nhập.");
                            break;
                        default:
                            ModelState.AddModelError("GeneralError", errorMessage);
                            break;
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
    }
}
