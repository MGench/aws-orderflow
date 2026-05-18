using Amazon.SQS;
using OrderProcessor;

var builder = Host.CreateApplicationBuilder(args);

// Register AWS SQS client
builder.Services.AddAWSService<IAmazonSQS>();

// Register the Worker background service
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
