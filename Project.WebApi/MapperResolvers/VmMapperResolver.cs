using Microsoft.Extensions.DependencyInjection;
using Project.WebApi.MappingProfiles;

namespace Project.WebApi.MapperResolvers
{
    public static class VmMapperResolver
    {
        public static IServiceCollection AddVmMapperService(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(VmMappingProfile));
            return services;
        }
    }
}





