using asirea_api.IServices;
using asirea_api.Services;
using CloudinaryDotNet;

namespace asirea_api.General.Config
{
    public static class CloudinaryConfig
    {
        public static IServiceCollection AddCloudinaryStorage(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var cloudName  = configuration["Cloudinary:CloudName"]
                ?? throw new InvalidOperationException("Cloudinary:CloudName no está configurado en appsettings.");
            var apiKey     = configuration["Cloudinary:ApiKey"]
                ?? throw new InvalidOperationException("Cloudinary:ApiKey no está configurado en appsettings.");
            var apiSecret  = configuration["Cloudinary:ApiSecret"]
                ?? throw new InvalidOperationException("Cloudinary:ApiSecret no está configurado en appsettings.");

            var account    = new Account(cloudName, apiKey, apiSecret);
            var cloudinary = new Cloudinary(account);
            cloudinary.Api.Secure = true;

            services.AddSingleton(cloudinary);
            services.AddScoped<IStorageService, CloudinaryStorageService>();

            return services;
        }
    }
}
