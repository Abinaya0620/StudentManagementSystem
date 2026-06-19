using System.Net.Http;
using System.Text.Json;
using SMS.Core.Models;
 public class ExternalApiService : IExternalApiService
 {
     private readonly HttpClient _httpClient;

     public ExternalApiService(HttpClient httpClient)
     {
         _httpClient = httpClient;
     }

     public async Task<string> GetRandomQuoteAsync()
    {
        var randomId = Random.Shared.Next(1, 101);

        var response = await _httpClient.GetAsync(
            $"https://jsonplaceholder.typicode.com/posts/{randomId}");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var post = JsonSerializer.Deserialize<PostResponse>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return post?.Title ?? "No title found";
    }
 }