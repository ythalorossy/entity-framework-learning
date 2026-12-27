using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests.EndToEnd.Api;

[TestFixture]
public class AuthorsControllerTests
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

    [Test]
    public async Task CreateAuthor_ValidPayload_ShouldReturnOk()
    {
        // Arrange
        var payload = new { name = "Ada Lovelace", email = $"ada-{Guid.NewGuid()}@example.com" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/Author", payload);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var content = await response.Content.ReadAsStringAsync();
        Assert.That(content, Is.Not.Empty);

        // The handler returns the AuthorId value object, which serializes as { "value": "<guid>" }.
        using var json = JsonDocument.Parse(content);
        var id = json.RootElement.GetProperty("value").GetGuid();
        Assert.That(id, Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public async Task CreateAuthor_DuplicateNameAndEmail_ShouldReturnConflict()
    {
        // Arrange - seed one author
        var payload = new { name = "Grace Hopper", email = "grace@example.com" };
        var first = await _client.PostAsJsonAsync("/api/Author", payload);
        Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        // Act - create the exact same author again
        var second = await _client.PostAsJsonAsync("/api/Author", payload);

        // Assert
        Assert.That(second.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));

        var body = await second.Content.ReadAsStringAsync();
        Assert.That(body, Does.Contain("already exists"));
    }

    [Test]
    public async Task CreateAuthor_EmptyPayload_ShouldReturnBadRequest()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/Author", new { name = "", email = "" });

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task CreateAuthor_MalformedJson_ShouldReturnBadRequest()
    {
        // Act
        using var content = new StringContent("{ not valid json", System.Text.Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("/api/Author", content);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
}
