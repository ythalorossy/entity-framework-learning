using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests.EndToEnd.Api;

[TestFixture]
public class BlogControllerTests
{
    private CustomWebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [SetUp]
    public void Setup()
    {
        _factory = new CustomWebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private static async Task<Guid> CreateBlogAsync(HttpClient client, string name, string siteUri)
    {
        var response = await client.PostAsJsonAsync("/api/Blog", new { id = (Guid?)null, name, siteUri });
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("value").GetGuid();
    }

    [Test]
    public async Task CreateBlog_BlankName_ShouldReturnBadRequest()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/Blog",
            new { id = (Guid?)null, name = "", siteUri = "https://blank-name.example.com" });

        // Assert - the handler raises ValidationException -> 400
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        var body = await response.Content.ReadAsStringAsync();
        Assert.That(body, Does.Contain("Name is required"));
    }

    [Test]
    public async Task CreateBlog_InvalidSiteUri_ShouldReturnBadRequest()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/Blog",
            new { id = (Guid?)null, name = "Bad URI Blog", siteUri = "" });

        // Assert - the handler raises ValidationException -> 400
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        var body = await response.Content.ReadAsStringAsync();
        Assert.That(body, Does.Contain("SiteUri"));
    }

    [Test]
    public async Task CreateBlog_ValidPayload_ShouldReturnOkWithId()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/Blog",
            new { id = (Guid?)null, name = "My Blog", siteUri = "https://myblog.example.com" });

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.GetProperty("value").GetGuid(), Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public async Task CreateBlog_DuplicateNameAndUri_ShouldReturnBadRequest()
    {
        // Arrange
        var payload = new { id = (Guid?)null, name = "Dup Blog", siteUri = "https://dup.example.com" };
        var first = await _client.PostAsJsonAsync("/api/Blog", payload);
        Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        // Act
        var second = await _client.PostAsJsonAsync("/api/Blog", payload);

        // Assert - the validate service raises ValidationException -> 400
        Assert.That(second.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        var body = await second.Content.ReadAsStringAsync();
        Assert.That(body, Does.Contain("already exists"));
    }

    [Test]
    public async Task GetBlog_ExistingBlog_ShouldReturnBlogDto()
    {
        // Arrange
        var blogId = await CreateBlogAsync(_client, "Readable Blog", "https://readable.example.com");

        // Act
        var response = await _client.GetAsync($"/api/Blog/{blogId}");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.GetProperty("id").GetGuid(), Is.EqualTo(blogId));
        Assert.That(json.RootElement.GetProperty("name").GetString(), Is.EqualTo("Readable Blog"));
    }

    [Test]
    public async Task GetBlog_InvalidGuidFormat_ShouldReturnBadRequest()
    {
        // Act
        var response = await _client.GetAsync("/api/Blog/not-a-guid");

        // Assert - GetBlog handler raises ValidationException -> 400
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task GetBlog_UnknownId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync($"/api/Blog/{Guid.NewGuid()}");

        // Assert - the handler raises BlogNotFoundLayerException -> 404
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task GetPostsForBlog_InvalidGuidFormat_ShouldReturnBadRequest()
    {
        // Act
        var response = await _client.GetAsync("/api/Blog/not-a-guid/posts");

        // Assert - the controller validates the id before dispatching
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task GetPostsForBlog_ExistingBlogWithPosts_ShouldReturnPosts()
    {
        // Arrange
        var suffix = Guid.NewGuid().ToString("N");
        var blogId = await CreateBlogAsync(_client, $"Posted Blog {suffix}", $"https://posted-{suffix}.example.com");

        var authorResponse = await _client.PostAsJsonAsync("/api/Author",
            new { name = $"Author {suffix}", email = $"{suffix}@example.com" });
        using (var authorJson = JsonDocument.Parse(await authorResponse.Content.ReadAsStringAsync()))
        {
            var authorId = authorJson.RootElement.GetProperty("value").GetGuid();

            var categoryResponse = await _client.PostAsJsonAsync("/api/Category", new { name = $"Cat {suffix}" });
            using var categoryJson = JsonDocument.Parse(await categoryResponse.Content.ReadAsStringAsync());
            var categoryId = categoryJson.RootElement.GetProperty("value").GetGuid();

            var postResponse = await _client.PostAsJsonAsync("/api/Post", new
            {
                blogId = blogId.ToString(),
                authorId = authorId.ToString(),
                categoryId = categoryId.ToString(),
                title = "A Post",
                content = "Content"
            });
            Assert.That(postResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        // Act
        var response = await _client.GetAsync($"/api/Blog/{blogId}/posts");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var posts = json.RootElement.EnumerateArray().ToList();
        Assert.That(posts, Has.Count.EqualTo(1));
        Assert.That(posts[0].GetProperty("title").GetString(), Is.EqualTo("A Post"));
        Assert.That(posts[0].GetProperty("blogId").GetGuid(), Is.EqualTo(blogId));
    }

    [Test]
    public async Task GetPostsForBlog_BlogWithNoPosts_ShouldReturnEmptyArray()
    {
        // Arrange
        var blogId = await CreateBlogAsync(_client, $"Empty Blog {Guid.NewGuid()}",
            $"https://empty-{Guid.NewGuid()}.example.com");

        // Act
        var response = await _client.GetAsync($"/api/Blog/{blogId}/posts");

        // Assert - an existing blog with no posts is a valid empty result, not a 404
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.ValueKind, Is.EqualTo(JsonValueKind.Array));
        Assert.That(json.RootElement.GetArrayLength(), Is.EqualTo(0));
    }

    [Test]
    public async Task GetPostsForBlog_UnknownBlog_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync($"/api/Blog/{Guid.NewGuid()}/posts");

        // Assert - the handler raises BlogNotFoundLayerException -> 404
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
