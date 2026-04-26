using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class ArticleIndexingBackgroundService : BackgroundService
{
    private readonly ConnectionFactory _connectionFactory;
    private readonly IServiceScopeFactory _scopeFactory;

    private IConnection? _connection;
    private IChannel? _channel;

    public ArticleIndexingBackgroundService(
        ConnectionFactory connectionFactory,
        IServiceScopeFactory scopeFactory)
    {
        _connectionFactory = connectionFactory;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _connection = await _connectionFactory.CreateConnectionAsync(stoppingToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await _channel.QueueDeclareAsync(
            queue: RabbitMqProducerService.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken
        );

        await _channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: stoppingToken
        );

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(eventArgs.Body.ToArray());

                var article = JsonSerializer.Deserialize<ArticleDocument>(json);

                if (article is not null)
                {
                    using var scope = _scopeFactory.CreateScope();

                    var searchService = scope.ServiceProvider
                        .GetRequiredService<ArticleSearchService>();

                    await searchService.IndexAsync(article);
                }

                await _channel.BasicAckAsync(
                    deliveryTag: eventArgs.DeliveryTag,
                    multiple: false
                );
            }
            catch
            {
                await _channel!.BasicNackAsync(
                    deliveryTag: eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: true
                );
            }
        };

        await _channel.BasicConsumeAsync(
            queue: RabbitMqProducerService.QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken
        );
    }
}