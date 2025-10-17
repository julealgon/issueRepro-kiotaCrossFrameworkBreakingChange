using julealgon.KiotaCrossFrameworkBreakingChange.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddApiClient();

var host = builder.Build();
host.Run();
