using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class RabbitMqProducerService
{
    public const string QueueName = "article-index-queue";

    private readonly ConnectionFactory _connectionFactory;

    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqProducerService(ConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    private async Task InitializeAsync()
    {
        _connection ??= await _connectionFactory.CreateConnectionAsync();

        _channel ??= await _connection.CreateChannelAsync();

        await _channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );
    }

    public async Task PublishArticleAsync(ArticleDocument article)
    {
        if (_channel is null)
        {
            await InitializeAsync();
        }

        var json = JsonSerializer.Serialize(article);
        var body = Encoding.UTF8.GetBytes(json);

        await _channel!.BasicPublishAsync(
            exchange: "",
            routingKey: QueueName,
            body: body
        );
    }
}