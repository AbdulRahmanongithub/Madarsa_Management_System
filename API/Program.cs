using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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



            // Add JWT authentication
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Issuer"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                    };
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
