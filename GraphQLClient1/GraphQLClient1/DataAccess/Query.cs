using System.Net.Http.Json;
using System.Text.Json;

public class Query
{
    private readonly HttpClient _http;

    public Query(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ArticleModel>> GetArticles()
    {
        var query = @"
        query {
            articles {
                id
                title
                fee
            }
        }";

        var response = await _http.PostAsJsonAsync("http://localhost:5000/graphql", new { query });

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        var articles = json
            .GetProperty("data")
            .GetProperty("articles");

        return JsonSerializer.Deserialize<List<ArticleModel>>(articles.ToString());
    }
}