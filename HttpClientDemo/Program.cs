using HttpClientDemo;

using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

HttpClient client = new()
{
    BaseAddress = new Uri("https://jsonplaceholder.typicode.com"),
    Timeout = TimeSpan.FromSeconds(30)
};

//var response = await client.GetAsync("posts/10");
//var content = await response.Content.ReadAsStringAsync();
//Console.WriteLine(content);

Console.WriteLine("Hämta en post");
var post = await GetPostAsync(client);
Console.WriteLine(post);

Console.WriteLine("\n\nHämta alla poster");
var posts = await GetPostsAsync(client);
//foreach (var p in posts)
//{
//    Console.WriteLine(p);
//}

for (int i = 0; i < 5; i++)
{
    Console.WriteLine(posts[i]);
}

Console.WriteLine("\n\nSkapa en post");
post = new Post()
{
    UserId = 1,
    Title = "Test by KYH",
    Body = "Test body with some meaningless but non-trivial amount of text"
};

var response = await SendPostAsync(client, post);
Console.WriteLine(response);




Console.ReadKey();

static async Task<Post> GetPostAsync(HttpClient client)
{
    await using Stream stream =
        await client.GetStreamAsync("posts/10");
    var post = await JsonSerializer.DeserializeAsync<Post>(stream);
    return post ?? new();
}

async Task<List<Post>> GetPostsAsync(HttpClient client)
{
    await using Stream stream =
        await client.GetStreamAsync("posts");
    var posts = await JsonSerializer.DeserializeAsync<List<Post>>(stream);
    return posts ?? new();
}

static async Task<Post> SendPostAsync(HttpClient client, Post post)
{
    //string jsonString = JsonSerializer.Serialize(post);
    //HttpContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");
    //var response = await client.PostAsync("/posts", content);

    // Annars kan man göra det enklare:
    var response = await client.PostAsJsonAsync("/posts", post);

    response.EnsureSuccessStatusCode();


    // Hämta den nya posten
    var result = await response.Content.ReadFromJsonAsync<Post>();
    return result;
}
