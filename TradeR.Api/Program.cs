using TradeR.Api.Services;
using TradeR.Api.Services.Interfaces;
using TradeR.Infrastructure.DependencyInjection;
using TradeR.Services.DependencyInjection;

namespace TradeR.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddBacktesting();
            builder.Services.AddScoped<IKrakenBacktestingService, KrakenBacktestingService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
