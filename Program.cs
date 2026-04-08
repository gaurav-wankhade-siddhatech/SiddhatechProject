using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using siddhatechproject.Exceptions;
using siddhatechproject.Mapping;
using siddhatechproject.Respository;
using siddhatechproject.Services;
using siddhatechproject.Servicesimpls;

namespace siddhatechproject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddScoped<BankServices, BankAccountServices>();

            builder.Services.AddDbContext<ApplicationContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddAutoMapper(typeof(AutoMapperConfig));   

  
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins("http://127.0.0.1:5500")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });     

            var app = builder.Build();

            app.UseExceptionHandler(appError =>
            {
                appError.Run(async context =>
                {
                    context.Response.ContentType = "application/json";
                    Console.WriteLine("check point");

                    var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                    if (contextFeature != null)
                    {
                        var ex = contextFeature.Error;

                        context.Response.StatusCode = ex switch
                        {
                            BankHolderNotExist => 200,
                            _ => 500
                        };

                        var response = new
                        {
                            StatusCode = context.Response.StatusCode,
                            Message = ex.Message
                        };

                        await context.Response.WriteAsync(JsonSerializer.Serialize(response));

                       
                    }
                });
            });

            app.UseHttpsRedirection();

            app.UseCors("AllowFrontend"); 

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}