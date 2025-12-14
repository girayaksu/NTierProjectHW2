using Microsoft.Extensions.DependencyInjection;
using Project.Bll.MappingProfiles;

namespace Project.Bll.DependencyResolvers
{
    public static class DtoMapperResolver
    {
        public static IServiceCollection AddDtoMapperService(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(DtoMappingProfile));
            return services;
        }
    }
}





