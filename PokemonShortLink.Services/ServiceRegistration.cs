using Microsoft.Extensions.DependencyInjection;
using PokemonShortLink.Services.BackgroundServices;
using PokemonShortLink.Services.Implementations;
using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Configuration;

namespace PokemonShortLink.Services
{
    public static class ServiceRegistration
    {
        /// <summary>
        /// Đăng ký tất cả services vào DI container.
        /// Gọi trong Program.cs: builder.Services.AddServices(builder.Configuration);
        /// </summary>
        public static IServiceCollection AddServices(
            this IServiceCollection services,
            Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            // Bind AppSettings từ appsettings.json
            services.Configure<AppSettings>(
                configuration.GetSection("AppSettings"));

            // Bind PokeApiSettings từ appsettings.json
            var pokeApiConfig = configuration.GetSection(PokeApiSettings.SectionName);
            services.Configure<PokeApiSettings>(pokeApiConfig);
            
            var pokeApiSettings = pokeApiConfig.Get<PokeApiSettings>() ?? new PokeApiSettings();
            // Business services
            services.AddScoped<IPokemonService, PokemonService>();
            services.AddScoped<IJobService, JobService>();
            // Background processing
            services.AddSingleton<JobQueue>();
            services.AddHostedService<PokemonGenerationWorker>();
            // PokéAPI HttpClient + Polly retry
            services.AddHttpClient<IPokeApiClient, PokeApiClient>(client =>
            {
                client.BaseAddress = new Uri(pokeApiSettings.BaseAddress);
                client.DefaultRequestHeaders.Add("User-Agent", pokeApiSettings.UserAgent);
                client.Timeout = TimeSpan.FromSeconds(pokeApiSettings.TimeoutSeconds);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                UseProxy = false,
                SslOptions = new System.Net.Security.SslClientAuthenticationOptions 
                {
                    RemoteCertificateValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
                },
                ConnectCallback = async (context, cancellationToken) =>
                {
                    // Force IPv4 lookup to prevent IPv6 networking issues causing extreme hang
                    var entry = await Dns.GetHostEntryAsync(context.DnsEndPoint.Host, AddressFamily.InterNetwork, cancellationToken);
                    var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    socket.NoDelay = true;
                    try
                    {
                        await socket.ConnectAsync(entry.AddressList[0], context.DnsEndPoint.Port, cancellationToken);
                        return new NetworkStream(socket, ownsSocket: true);
                    }
                    catch
                    {
                        socket.Dispose();
                        throw;
                    }
                }
            })
            .AddStandardResilienceHandler(options =>
            {
                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(pokeApiSettings.AttemptTimeoutSeconds);
                options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(pokeApiSettings.TotalRequestTimeoutSeconds);
                options.Retry.MaxRetryAttempts = pokeApiSettings.MaxRetryAttempts;
                options.Retry.Delay = TimeSpan.FromSeconds(pokeApiSettings.RetryDelaySeconds);
                options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(pokeApiSettings.CircuitBreakerSamplingDurationSeconds);
            });

            return services;
        }
    }
}
