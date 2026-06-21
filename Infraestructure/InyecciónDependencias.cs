using Domain;
using Infraestructure.Data;
using Infraestructure.Data.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infraestructure;

public static class InyecciónDependencias
{
    public static void AddInfrastructure(this IServiceCollection services)
    {
        var connectionString = services
            .BuildServiceProvider()
            .GetRequiredService<IConfiguration>()
            .GetConnectionString("abnbdb");
        services.AddDbContext<ApplicationContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IDepartamentoRepository , DepartamentoRepository>();
    }
}
