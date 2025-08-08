using Paymob.Abstraction;
using Paymob.Abstraction.Payment;
using Paymob.Abstraction.Payment.RequiredPaymentData;
using Paymob.Helpers;
using Paymob.Helpers.GeneralPaymentSettings;
using Paymob.Helpers.OnlinePaymentCardSettings;

namespace Paymob
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.Configure<PaymobSettings>(builder.Configuration.GetSection("Paymob"));
            builder.Services.Configure<OnlineCardSettings>(builder.Configuration.GetSection("Paymob:OnlineCard"));
            builder.Services.AddScoped<IPayment, Payment>();
            builder.Services.AddScoped<IRequirePayment, RequiredPayment>();
            builder.Services.AddScoped<IPaymentSettings, OnlineCardSettings>();
            builder.Services.AddScoped<HttpClient>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
