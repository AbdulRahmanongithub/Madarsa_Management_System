using Microsoft.EntityFrameworkCore;
using MMSAPI.Model;

namespace MMSAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddDbContext<MMSDBContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("strConnection")));

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: "allowCors",
                    builder =>
                    {
                        builder.WithOrigins("http://localhost:4200")
                               .AllowCredentials()
                               .AllowAnyHeader()
                               .AllowAnyMethod();
                    });
            });



            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseRouting(); // ✅ Add this

            app.UseCors("allowCors"); // ✅ Add this between UseRouting and UseAuthorization

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
