using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NuGet.Common;
using System.Net;
using System.Net.Http.Headers;
using AssignmentMVC.Models;

namespace AssignmentMVC.Controllers
{
    public class CustomerController : Controller
    {

        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;

        public CustomerController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiBaseUrl = configuration["API:BaseUrl"] ?? throw new InvalidOperationException("API Base URL is not configured.");
            _httpClient.BaseAddress = new Uri(_apiBaseUrl);

        }
        public IActionResult Index()
        {
            return View();
        }
        
        [HttpGet]
        public async Task<IActionResult> MonAn()
        {
            var token = HttpContext.Session.GetString("AccessToken");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(); 
            }

            using (var request = new HttpRequestMessage(HttpMethod.Get, _apiBaseUrl + "/customer/get-mon"))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json")); // Đảm bảo API nhận JSON

                var response = await _httpClient.SendAsync(request);
                Console.WriteLine($"Response Status Code: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var monAns = JsonConvert.DeserializeObject<List<MonAn>>(await response.Content.ReadAsStringAsync());
                    return View(monAns);
                }
            }

            return View(new List<MonAn>());
        }
        public IActionResult MonAnChiTiet( )
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> MonAnChiTiet(string id)
        {
            try
            {
                var token = HttpContext.Session.GetString("AccessToken");
                if (string.IsNullOrEmpty(token))
                {
                    return Unauthorized();
                }
                Console.WriteLine(token);
                var findProduct = await _httpClient.GetAsync($"{_apiBaseUrl}/customer/get-mon/{id}");

                var findProductReuslt = await findProduct.Content.ReadAsStringAsync();
                Console.WriteLine(findProductReuslt);

                var findProductData = JsonConvert.DeserializeObject<MonAn>(findProductReuslt);
                return View(findProductData);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi Deserialize: {ex.Message}");
                return View(null);
            }
            


            //using (var request = new HttpRequestMessage(HttpMethod.Get, $"{_apiBaseUrl}/customer/get-mon/{id}"))
            //{
            //    Console.WriteLine(request.Headers.Authorization);
            //    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            //    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            //    var response = await _httpClient.SendAsync(request);
            //    Console.WriteLine($"Response Status Code: {response.StatusCode}");

            //    if (response.IsSuccessStatusCode)
            //    {
            //        var jsonString = await response.Content.ReadAsStringAsync();

            //        try
            //        {
            //            //if (!jsonString.Trim().StartsWith("["))
            //            //{
            //            var monAn = JsonConvert.DeserializeObject<MonAn>(jsonString);
            //            var newMonAn = new MonAn()
            //            {
            //                TenMon = monAn.TenMon,
            //                GiaMon = monAn.GiaMon,
            //                AnhMon = monAn.AnhMon,
            //            };
            //            return View(newMonAn);
            //            //}

            //            //var monAnList = JsonConvert.DeserializeObject<List<MonAn>>(jsonString);
            //            //var monAnSingle = monAnList?.FirstOrDefault();
            //            //return View(monAnSingle);
            //        }

            //        catch (Exception ex)
            //        {
            //            Console.WriteLine($"Lỗi Deserialize: {ex.Message}");
            //            Console.WriteLine($"Response Content: {jsonString}");
            //            return View(null);
            //        }
            //    }
            //}
            return View(null);
        }


    }
}
