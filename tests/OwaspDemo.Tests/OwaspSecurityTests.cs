using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace OwaspDemo.Tests;

public class OwaspSecurityTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public OwaspSecurityTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(_ => { });
    }

    [Fact]
    public async Task BrokenAccessControl_VulnerableEndpoint_AllowsReadingOtherUsersOrder()
    {
        var client = await CreateAuthenticatedClientAsync("alice");

        var response = await client.GetAsync("/api/orders/vulnerable/3"); // order 3 belongs to bob

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task BrokenAccessControl_SecureEndpoint_BlocksReadingOtherUsersOrder()
    {
        var client = await CreateAuthenticatedClientAsync("alice");

        var response = await client.GetAsync("/api/orders/secure/3"); // order 3 belongs to bob

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Authorization_UserCannotCallAdminSecureEndpoint()
    {
        var client = await CreateAuthenticatedClientAsync("alice");

        var response = await client.GetAsync("/api/admin/secure/users");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task InsecureDesign_SecureOrderCreationRejectsNegativeTotal()
    {
        var client = await CreateAuthenticatedClientAsync("alice");

        var response = await client.PostAsJsonAsync("/api/orders/secure", new { product = "Bad", total = -50 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Ssrf_SecureEndpointRejectsLocalhost()
    {
        var client = await CreateAuthenticatedClientAsync("alice");

        var response = await client.PostAsJsonAsync("/api/externalfetch/secure", new { url = "http://localhost:5000/admin" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private async Task<HttpClient> CreateAuthenticatedClientAsync(string userName)
    {
        var client = _factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new { userName, password = "Password123!" });
        loginResponse.EnsureSuccessStatusCode();

        var json = await loginResponse.Content.ReadAsStringAsync();
        var token = JsonDocument.Parse(json).RootElement.GetProperty("access_token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}
