namespace TradeR.UI.Api
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApiClients(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            if (!Uri.TryCreate(configuration["Api:BaseUrl"], UriKind.Absolute, out var baseUrl))
            {
                throw new ArgumentException("Api:BaseUrl must be an absolute URL.", nameof(configuration));
            }

            services.AddHttpClient<IBacktestsApiClient, BacktestsApiClient>(client => client.BaseAddress = baseUrl);

            return services;
        }
    }
}
