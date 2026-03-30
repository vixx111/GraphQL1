using System.Net.Http.Json;
using System.Text.Json;

public class Mutation
{
    private readonly HttpClient _http;

    public Mutation(HttpClient http)
    {
        _http = http;
    }

    public async Task<CreateAuthorReturnModel> CreateAuthor(CreateAuthorModel model)
    {
        var query = $@"
        mutation {{
            addAuthor(name: ""{model.Name}"", email: ""{model.Email}"") {{
                id
                fullName
                email
            }}
        }}";

        var response = await _http.PostAsJsonAsync("http://localhost:5000/graphql", new { query });

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        var data = json
            .GetProperty("data")
            .GetProperty("addAuthor");

        return JsonSerializer.Deserialize<CreateAuthorReturnModel>(data.ToString());
    }
}