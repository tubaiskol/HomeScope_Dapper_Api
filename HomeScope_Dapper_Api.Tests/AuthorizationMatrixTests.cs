using System.Net;
using System.Net.Http.Json;

namespace HomeScope_Dapper_Api.Tests;

public class AuthorizationMatrixTests
{
    [Theory]
    [InlineData("/api/Statistics/summary")]
    [InlineData("/api/Account/me")]
    [InlineData("/api/Favorites/mine")]
    [InlineData("/api/Products/mine")]
    [InlineData("/api/Contact")]
    public async Task AnonymousUser_Receives401_OnProtectedEndpoints(string endpoint)
    {
        await using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(endpoint);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(30, "member.one", "Member")]
    [InlineData(20, "agent.one", "Agent")]
    public async Task NonAdminRoles_Receive403_OnAdminEndpoints(int userId, string userName, string role)
    {
        await using var factory = new ApiTestFactory();
        using var client = factory.CreateAuthenticatedClient(userId, userName, role);

        var statsResponse = await client.GetAsync("/api/Statistics/summary");
        var contactsResponse = await client.GetAsync("/api/Contact");
        var createProductResponse = await client.PostAsJsonAsync("/api/Products", new
        {
            Title = "Blocked",
            Price = 1000m,
            City = "Istanbul",
            District = "Sisli",
            Address = "Demo",
            CategoryId = 1,
            Type = "For Sale"
        });

        Assert.Equal(HttpStatusCode.Forbidden, statsResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, contactsResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, createProductResponse.StatusCode);
    }

    [Fact]
    public async Task AdminRole_Receives200_OnAdminEndpoints()
    {
        await using var factory = new ApiTestFactory();
        using var client = factory.CreateAuthenticatedClient(10, "test.admin", "Admin");

        var statsResponse = await client.GetAsync("/api/Statistics/summary");
        var contactsResponse = await client.GetAsync("/api/Contact");

        Assert.Equal(HttpStatusCode.OK, statsResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, contactsResponse.StatusCode);
    }

    [Theory]
    [InlineData("/api/Products/search")]
    [InlineData("/api/Products/deals")]
    [InlineData("/api/Testimonials")]
    [InlineData("/api/PopularLocation")]
    public async Task PublicEndpoints_RemainAccessibleAnonymously(string endpoint)
    {
        await using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(endpoint);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
