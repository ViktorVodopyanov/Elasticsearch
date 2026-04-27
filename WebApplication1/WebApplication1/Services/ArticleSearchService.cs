using Elastic.Clients.Elasticsearch;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class ArticleSearchService
{
    private const string IndexName = "cdc.article.articledocuments";

    private readonly ElasticsearchClient _client;

    public ArticleSearchService(ElasticsearchClient client)
    {
        _client = client;
    }

    public async Task<IReadOnlyCollection<ArticleDocument>> SearchAsync(string query)
    {
        var response = await _client.SearchAsync<ArticleDocument>(s => s
            .Indices(IndexName)
            .Query(q => q
                .MultiMatch(mm => mm
                    .Query(query)
                    .Fields(new[] { "Title", "Content" })
                )
            )
        );

        return response.Documents;
    }
}