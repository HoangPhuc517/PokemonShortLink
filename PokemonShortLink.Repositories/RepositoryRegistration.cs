using Microsoft.Extensions.DependencyInjection;

namespace PokemonShortLink.Repositories
{
    public static class RepositoryRegistration
    {
        public static IServiceCollection AddRepository(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(connectionString));
            return services;
        }
    }
}
