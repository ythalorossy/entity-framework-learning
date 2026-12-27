using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests.EndToEnd.Api;

[TestFixture]
public class PostControllerTests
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

    private static async Task<Guid> ReadIdAsync(HttpResponseMessage response)
    {
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("value").GetGuid();
    }

    private async Task<(Guid BlogId, Guid AuthorId, Guid CategoryId)> SeedAsync()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var blogId = await ReadIdAsync(await _client.PostAsJsonAsync("/api/Blog",
            new { id = (Guid?)null, name = $"Blog {suffix}", siteUri = $"https://{suffix}.example.com" }));

        var authorId = await ReadIdAsync(await _client.PostAsJsonAsync("/api/Author",
            new { name = $"Author {suffix}", email = $"{suffix}@example.com" }));

        var categoryId = await ReadIdAsync(await _client.PostAsJsonAsync("/api/Category",
            new { name = $"Category {suffix}" }));

        return (blogId, authorId, categoryId);
    }

    [Test]
    public async Task CreatePost_ValidPayload_ShouldReturnOkWithId()
    {
        // Arrange
        var (blogId, authorId, categoryId) = await SeedAsync();

        // Act
        var response = await _client.PostAsJsonAsync("/api/Post", new
        {
            blogId = blogId.ToString(),
            authorId = authorId.ToString(),
            categoryId = categoryId.ToString(),
            title = "Hello World",
            content = "Some content"
        });

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.GetProperty("value").GetGuid(), Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public async Task CreatePost_DuplicatePost_ShouldReturnConflict()
    {
        // Arrange
        var (blogId, authorId, categoryId) = await SeedAsync();

        var payload = new
        {
            blogId = blogId.ToString(),
            authorId = authorId.ToString(),
            categoryId = categoryId.ToString(),
            title = "Duplicate Title",
            content = "Duplicate Content"
        };

        var first = await _client.PostAsJsonAsync("/api/Post", payload);
        Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        // Act
        var second = await _client.PostAsJsonAsync("/api/Post", payload);

        // Assert - PostAlreadyExistsLayerException -> 409
        Assert.That(second.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
    }

    [Test]
    public async Task CreatePost_UnknownBlogId_ShouldReturnNotFound()
    {
        // Arrange
        var (_, authorId, categoryId) = await SeedAsync();

        // Act
        var response = await _client.PostAsJsonAsync("/api/Post", new
        {
            blogId = Guid.NewGuid().ToString(),
            authorId = authorId.ToString(),
            categoryId = categoryId.ToString(),
            title = "Orphan",
            content = "No blog"
        });

        // Assert - BlogNotFoundLayerException -> 404
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task CreatePost_UnknownCategoryId_ShouldReturnNotFound()
    {
        // Arrange
        var (blogId, authorId, _) = await SeedAsync();

        // Act
        var response = await _client.PostAsJsonAsync("/api/Post", new
        {
            blogId = blogId.ToString(),
            authorId = authorId.ToString(),
            categoryId = Guid.NewGuid().ToString(),
            title = "Orphan",
            content = "No category"
        });

        // Assert - CategoryNotFoundException -> 404
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task CreatePost_MalformedGuid_ShouldReturnInternalServerError()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/Post", new
        {
            blogId = "not-a-guid",
            authorId = "not-a-guid",
            categoryId = "not-a-guid",
            title = "Bad",
            content = "Bad"
        });

        // Assert - Guid.Parse throws FormatException -> 500
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
    }

    [Test]
    public async Task ClonePost_ExistingPost_ShouldReturnOkWithNewId()
    {
        // Arrange
        var (blogId, authorId, categoryId) = await SeedAsync();

        var postId = await ReadIdAsync(await _client.PostAsJsonAsync("/api/Post", new
        {
            blogId = blogId.ToString(),
            authorId = authorId.ToString(),
            categoryId = categoryId.ToString(),
            title = "Original",
            content = "Original content"
        }));

        // Act
        var response = await _client.PostAsJsonAsync("/api/Post/clone", new { postId = postId.ToString() });

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var clonedId = json.RootElement.GetProperty("value").GetGuid();
        Assert.That(clonedId, Is.Not.EqualTo(Guid.Empty));
        Assert.That(clonedId, Is.Not.EqualTo(postId));
    }

    [Test]
    public async Task ClonePost_UnknownPost_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/Post/clone", new { postId = Guid.NewGuid().ToString() });

        // Assert - PostNotFoundException -> 404
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task AddCategoryToPost_ExistingPost_ShouldReturnOk()
    {
        // Arrange
        var (blogId, authorId, categoryId) = await SeedAsync();

        var postId = await ReadIdAsync(await _client.PostAsJsonAsync("/api/Post", new
        {
            blogId = blogId.ToString(),
            authorId = authorId.ToString(),
            categoryId = categoryId.ToString(),
            title = "To Reclassify",
            content = "Content"
        }));

        // Act
        var response = await _client.PostAsJsonAsync($"/api/Post/{postId}/categories",
            new { postId = postId.ToString(), categoryId = categoryId.ToString() });

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task AddCategoryToPost_UnknownPost_ShouldReturnNotFound()
    {
        // Arrange
        var (_, _, categoryId) = await SeedAsync();

        // Act
        var response = await _client.PostAsJsonAsync($"/api/Post/{Guid.NewGuid()}/categories",
            new { postId = Guid.NewGuid().ToString(), categoryId = categoryId.ToString() });

        // Assert - PostNotFoundException -> 404
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
