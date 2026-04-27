using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/articles")]
public class ArticlesController : ControllerBase
{
    private readonly ArticleDbContext _context;

    public ArticlesController(ArticleDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateArticle([FromBody] ArticleDocument article)
    {
        await _context.ArticleDocuments.AddAsync(article);
        await _context.SaveChangesAsync();

        return Accepted(new
        {
            message = "Статья сохранена в MariaDB",
            article.Id
        });
    }
}