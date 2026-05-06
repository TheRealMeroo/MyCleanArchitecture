using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyRegistry
    {
        private static void AddService<TService, TImplementation>(this IServiceCollection services, RepositoryLifeCycle repositoryLifeCycle)
            where TService : class
            where TImplementation : class, TService
        {
            switch (repositoryLifeCycle)
            {
                case RepositoryLifeCycle.Singleton:
                    services.AddSingleton<TService, TImplementation>();
                    break;

                case RepositoryLifeCycle.Scoped:
                    services.AddScoped<TService, TImplementation>();
                    break;

                case RepositoryLifeCycle.Transient:
                    services.AddTransient<TService, TImplementation>();
                    break;
            }
        }

        public static void AddUserRepository(this IServiceCollection services, RepositoryLifeCycle repositoryLifeCycle) =>
            services.AddService<IUserRepository, UserRepository>(repositoryLifeCycle);
    }
}


public enum RepositoryLifeCycle
{
    Singleton = 1,
    Scoped = 2,
    Transient = 3
}