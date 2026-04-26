using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/search")]
    public class SearchController : ControllerBase
    {
        private readonly ArticleSearchService _service;

        public SearchController(ArticleSearchService service)
        {
            _service = service;
        }

        [HttpGet("index")]
        public async Task<IActionResult> Index()
        {
            var documents = new[]
            {
            new ArticleDocument
            {
                Id = 1,
                Title = "ASP.NET Core и Elasticsearch",
                Content = "Моя первая статья по ASP.NET Core и Elasticsearch"
            },
            new ArticleDocument
            {
                Id = 2,
                Title = "Полнотекстовый поиск",
                Content = "Полнотекстовый поиск в .NET"
            },
            new ArticleDocument
            {
                Id = 3,
                Title = "Elasticsearch 9",
                Content = "Работа с Elasticsearch 9 - быстрый старт"
            }
        };

            await _service.IndexAsync(documents);

            return Ok(new { message = "Тестовые данные загружены" });
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return BadRequest("Параметр q обязателен");
            }

            var result = await _service.SearchAsync(q);

            return Ok(result);
        }
    }
}
