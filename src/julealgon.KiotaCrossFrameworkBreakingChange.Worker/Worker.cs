using ApiSdk;

namespace julealgon.KiotaCrossFrameworkBreakingChange.Worker;

public class Worker(ApiClient apiClient) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await apiClient.Hello.GetAsync();
            await Task.Delay(1000, stoppingToken);
        }
    }
}
