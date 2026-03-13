var builder = DistributedApplication.CreateBuilder(args);

var marketData = builder.AddProject<Projects.TradeFlow_MarketDataService>("marketdata")
    .WithHttpHealthCheck("/health");

var apiService = builder.AddProject<Projects.TradeFlow_ApiService>("apiservice")
    .WithHttpHealthCheck("/health")
    .WithReference(marketData)  
    .WaitFor(marketData);       

builder.AddProject<Projects.TradeFlow_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WithReference(marketData)
    .WaitFor(apiService);

builder.Build().Run();
