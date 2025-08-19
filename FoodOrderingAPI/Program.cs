using Microsoft.OpenApi.Models;

namespace FoodOrderingAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Add services to the container
            builder.Services.AddControllers();

            // Swagger / OpenAPI config
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Food Ordering API",
                    Version = "v1",
                    Description = "Mini Food Ordering System (Admin + Customer + Invoice)"
                });
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.UseHttpsRedirection();

                app.UseAuthorization();

                //Map Controllers
                app.MapControllers();

                app.Run();
            }
        }
    }
}
