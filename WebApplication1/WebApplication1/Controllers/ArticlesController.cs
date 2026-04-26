using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/articles")]
public class ArticlesController : ControllerBase
{
    private readonly RabbitMqProducerService _producer;

    public ArticlesController(RabbitMqProducerService producer)
    {
        _producer = producer;
    }

    [HttpPost]
    public async Task<IActionResult> CreateArticle([FromBody] ArticleDocument article)
    {
        await _producer.PublishArticleAsync(article);

        return Accepted(new
        {
            message = "Статья принята в обработку",
            article.Id
        });
    }
}