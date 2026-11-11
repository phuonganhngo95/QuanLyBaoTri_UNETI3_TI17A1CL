// Họ và tên: Hà Đức Anh
// Mã sinh viên: 23103100113
// Nội dung thực hiện: sua chuoi ket noi va them session va filter yeu cau dang nhap
using Microsoft.EntityFrameworkCore;
using QuanLyBaoTri_UNETI3_TI17A1CL.Filters;
using QuanLyBaoTri_UNETI3_TI17A1CL.Repositories;
using QuanLyBaoTri_UNETI3_TI17A1CL.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AppDbContext")));

var connectionString = builder.Configuration.GetConnectionString("AppDbContext")
    ?? throw new InvalidOperationException(
        "Connection string 'AppDbContext' not found."
    );

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<YeuCauDangNhapAttribute>();
});

builder.Services.AddScoped<ITiepNhanYeuCauRepository, TiepNhanYeuCauRepository>();
builder.Services.AddScoped<ILoaiThietBiRepository, LoaiThietBiRepository>();
builder.Services.AddScoped<ITaiKhoanRepository, TaiKhoanRepository>();
builder.Services.AddScoped<ITiepNhanYeuCauService, TiepNhanYeuCauService>();
builder.Services.AddScoped<ILichSuaChuaRepository, LichSuaChuaRepository>();
builder.Services.AddScoped<ILichSuaChuaService, LichSuaChuaService>();
builder.Services.AddScoped<IKetQuaSuaChuaRepository, KetQuaSuaChuaRepository>();
builder.Services.AddScoped<IKetQuaSuaChuaService, KetQuaSuaChuaService>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IThongKeRepository, ThongKeRepository>();
builder.Services.AddScoped<IThongKeService, ThongKeService>();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
