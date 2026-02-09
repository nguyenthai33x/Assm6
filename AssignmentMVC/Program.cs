using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
    });

// Cấu hình Session
builder.Services.AddSession();
builder.Services.AddDistributedMemoryCache();

// Đăng ký HttpClient
builder.Services.AddHttpClient();

// Đăng ký IHttpContextAccessor để dùng Session trong Controller
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

// Cấu hình Authentication nếu sử dụng JWT
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = builder.Configuration["JWT:ValidIssuer"]; // Sử dụng "ValidIssuer"
        options.Audience = builder.Configuration["JWT:ValidAudience"]; // Sử dụng "ValidAudience"
        options.RequireHttpsMetadata = false; // Để phát triển, cần bật true trên môi trường production
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Kích hoạt Session trước khi dùng Authentication
app.UseSession();

app.UseAuthentication(); // Xác thực người dùng
app.UseAuthorization(); // Kiểm tra quyền hạn

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
