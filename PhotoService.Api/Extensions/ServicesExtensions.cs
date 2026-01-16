using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PhotoService.Application.Abstractions;
using PhotoService.Application.Photos;
using PhotoService.Domain.Abstractions;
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
        services.AddScoped<IPhotoRepository,PhotoRepository>();
        services.AddScoped<IPhotoService,Application.Services.PhotoService>();
        
        return services;
    }

    public static IServiceCollection RegisterValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreatePhotoRequestValidator>();
        
        return services;
    }
}