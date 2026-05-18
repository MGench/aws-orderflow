using Amazon.SQS;
using Amazon.SQS.Model;

namespace OrderProcessor;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IAmazonSQS _sqs;
    private readonly string _queueUrl = "https://sqs.eu-west-2.amazonaws.com/960010864083/order-queue";

    public Worker(ILogger<Worker> logger, IAmazonSQS sqs)
    {
        _logger = logger;
        _sqs = sqs;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Worker started and listening for messages...");

        while (!stoppingToken.IsCancellationRequested)
        {
            var response = await _sqs.ReceiveMessageAsync(new ReceiveMessageRequest
            {
                QueueUrl = _queueUrl,
                MaxNumberOfMessages = 5,
                WaitTimeSeconds = 10
            });

            // If no messages, continue polling
            if (response.Messages == null || response.Messages.Count == 0)
            {
                continue;
            }

            foreach (var message in response.Messages)
            {
                if (message == null || message.Body == null)
                {
                    _logger.LogWarning("Received an empty or null message. Skipping...");
                    continue;
                }

                _logger.LogInformation("Processing order: {Message}", message.Body);

                // TODO: Add real processing logic here

                await _sqs.DeleteMessageAsync(_queueUrl, message.ReceiptHandle);
            }
        }
    }
}
