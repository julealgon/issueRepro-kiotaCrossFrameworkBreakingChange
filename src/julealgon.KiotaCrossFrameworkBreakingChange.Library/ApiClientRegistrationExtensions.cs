using julealgon.KiotaCrossFrameworkBreakingChange.Library;

namespace Microsoft.Extensions.DependencyInjection;

public static class ApiClientRegistrationExtensions
{
    public static IServiceCollection AddApiClient(this IServiceCollection services)
    {
        return services
            .AddHttpClient<ApiClientFactory>()
            .Services
            .AddTransient(p => p.GetRequiredService<ApiClientFactory>().Create());
    }
}
