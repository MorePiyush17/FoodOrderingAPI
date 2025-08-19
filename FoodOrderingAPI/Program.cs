using FoodOrderingAPI.Services;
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
            builder.Services.AddSingleton<MenuService>();


            // Swagger / OpenAPI config
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen();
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
