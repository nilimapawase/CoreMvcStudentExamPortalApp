using CoreMvcStudentExamPortalApp.Implementation;
using CoreMvcStudentExamPortalApp.Interface;
using CoreMvcStudentExamPortalApp.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddDbContext<CoreMvcStudentExamPortalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyCon"))
);
builder.Services.AddTransient<ICourseService,CourseService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Course}/{action=Course}/{id?}");

app.Run();
