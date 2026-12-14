using AwesomeAssertions;

namespace APITests;

public class EndpointsTests(CustomWebAppFactory factory) : IClassFixture<CustomWebAppFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Normal_Returns_OK()
    {
        var response = await _client.GetAsync("/Normal");
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Normal_Returns_Object_OK()
    {
        var response = await _client.GetFromJsonAsync<Person>("/Normal");
        response.Should().NotBeNull();
        response.FirstName.Should().NotBeEmpty();
        response.LastName.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Typed_Returns_OK()
    {
        var response = await _client.GetAsync("/Typed");
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Typed_Returns_Object_OK()
    {
        var response = await _client.GetFromJsonAsync<Person>("/Typed");
        response.Should().NotBeNull();
        response.FirstName.Should().NotBeEmpty();
        response.LastName.Should().NotBeEmpty();
    }
}