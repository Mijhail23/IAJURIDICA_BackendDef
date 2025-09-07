using IAJURIDICA_BackendDef.Models;
using Microsoft.EntityFrameworkCore;

namespace IAJURIDICA_BackendDef
{
    public class Program
    {
        public static void Main(string[] args)

        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddHttpClient(); // Integración HttpClient para Gemini

            // CORS para frontend Quasar
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowQuasar", policy =>
                {
                    policy.WithOrigins("http://localhost:9001")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // Dependency Injection para DbContext
            builder.Services.AddDbContext<LegalAIDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowQuasar");
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
