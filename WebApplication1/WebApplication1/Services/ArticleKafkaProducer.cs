using Confluent.Kafka;
using System.Text.Json;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class ArticleKafkaProducer
{
    private const string TopicName = "articles";

    private readonly IProducer<string, string> _producer;

    public ArticleKafkaProducer(IProducer<string, string> producer)
    {
        _producer = producer;
    }

    public async Task PublishAsync(ArticleDocument article)
    {
        var json = JsonSerializer.Serialize(article, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await _producer.ProduceAsync(TopicName, new Message<string, string>
        {
            Key = article.Id.ToString(),
            Value = json
        });
    }
}