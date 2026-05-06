using Infrastructure;

namespace WebApi.Common
{
    public static class Extensions
    {
        public static void SetupDI(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment env)
        {
            services.AddUserRepository(RepositoryLifeCycle.Singleton);
        }
    }
}
