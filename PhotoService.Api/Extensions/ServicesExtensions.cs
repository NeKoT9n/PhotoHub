using Microsoft.EntityFrameworkCore;
using PhotoService.Infostructure.DataAccess;
using PhotoService.Infostructure.DataAccess.Repositories;

namespace PhotoService.Api.Extensions;

public static class ServicesExtensions
{
    public static IServiceCollection RegisterDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PhotoDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString(nameof(PhotoDbContext)));
        });
        
        return services;
    }
    
    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<PhotoRepository>();
        
        return services;
    }
}