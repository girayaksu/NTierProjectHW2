using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Project.Dal.ContextClasses;

namespace Project.Bll.DependencyResolvers
{
    public static class DbContextResolver
    {
        public static IServiceCollection AddDbContextService(this IServiceCollection services)
        {
            services.AddDbContext<MyContext>(options => options.UseSqlServer("Server=.;Database=NTierProjectHW2Db;Trusted_Connection=True;TrustServerCertificate=True"));
            return services;
        }
    }
}

