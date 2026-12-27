using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests.EndToEnd.Api;

[TestFixture]
public class CategoryControllerTests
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
    public async Task CreateCategory_ValidPayload_ShouldReturnOkWithId()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/Category", new { name = "Technology" });

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.That(json.RootElement.GetProperty("value").GetGuid(), Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public async Task CreateCategory_DuplicateName_ShouldReturnBadRequest()
    {
        // Arrange
        var payload = new { name = "Duplicate Category" };
        var first = await _client.PostAsJsonAsync("/api/Category", payload);
        Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        // Act
        var second = await _client.PostAsJsonAsync("/api/Category", payload);

        // Assert - the validate service raises ValidationException -> 400
        Assert.That(second.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        var body = await second.Content.ReadAsStringAsync();
        Assert.That(body, Does.Contain("already exists"));
    }

    [Test]
    public async Task CreateCategory_BlankName_ShouldReturnBadRequest()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/Category", new { name = "" });

        // Assert - the validate service raises ValidationException -> 400
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        var body = await response.Content.ReadAsStringAsync();
        Assert.That(body, Does.Contain("Name is required"));
    }
}
