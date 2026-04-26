using Elastic.Clients.Elasticsearch;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class ArticleSearchService
{
    private const string IndexName = "articles";

    private readonly ElasticsearchClient _client;

    public ArticleSearchService(ElasticsearchClient client)
    {
        _client = client;
    }

    public async Task IndexAsync(ArticleDocument document)
    {
        var response = await _client.IndexAsync(document, i => i
            .Index(IndexName)
            .Id(document.Id)
            .Refresh(Refresh.True)
        );

        if (!response.IsValidResponse)
        {
            throw new InvalidOperationException("Ошибка индексации документа в Elasticsearch");
        }
    }

    public async Task<IReadOnlyCollection<ArticleDocument>> SearchAsync(string query)
    {
        var response = await _client.SearchAsync<ArticleDocument>(s => s
            .Indices(IndexName)
            .Query(q => q
                .MultiMatch(mm => mm
                    .Query(query)
                    .Fields(new[] { "title", "content" })
                )
            )
        );

        return response.Documents;
    }
}