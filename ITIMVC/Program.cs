using ITIMVC.Filters;
using ITIMVC.IRepo;
using ITIMVC.Models;
using ITIMVC.Repo;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews( options => 
                options.Filters.Add<ExceptionHandleFilter>()
            );
            builder.Services.AddDbContext<AppDbContext>(
                op => op.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );
            //register repos
            builder.Services.AddScoped<IStudentRepo, StudentRepo>();
            builder.Services.AddScoped<IInstructorRepo, InstructorRepo>();
            builder.Services.AddScoped<ICourseRepo, CourseRepo>();
            builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();
            builder.Services.AddScoped<IStudentCourseRepo, StudentCourseRepo>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
