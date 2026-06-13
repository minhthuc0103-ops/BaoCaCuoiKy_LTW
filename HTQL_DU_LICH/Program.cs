using HTQL_DU_LICH.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Đăng ký các dịch vụ ---
builder.Services.AddControllersWithViews();

// Đăng ký DbContext với tính năng tự động thử lại khi kết nối lỗi
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    ));

// Đăng ký dịch vụ Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Đăng ký HttpContextAccessor (để dùng trong Controller/View)
builder.Services.AddHttpContextAccessor();

// Đăng ký HttpClient + dịch vụ AI lập lộ trình (gọi OpenRouter)
builder.Services.AddHttpClient();
builder.Services.AddScoped<HTQL_DU_LICH.Services.AiPlannerService>();

var app = builder.Build();

// --- Tự động áp dụng migration + seed dữ liệu mẫu (tài khoản Admin, địa điểm) ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.Migrate();
        HTQL_DU_LICH.Data.SeedData.Initialize(db);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi khi migrate/seed database.");
    }
}

// --- 2. Cấu hình HTTP request pipeline ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Kích hoạt Session (Phải đặt sau UseRouting)
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();