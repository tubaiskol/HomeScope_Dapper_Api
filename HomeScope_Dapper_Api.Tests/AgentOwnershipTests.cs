using System.Net;
using System.Net.Http.Json;
using HomeScope_Dapper_Api.DTOs.ProductDTOs;

namespace HomeScope_Dapper_Api.Tests;

public class AgentOwnershipTests
{
    [Fact]
    public async Task Agent_GetsOnlyOwnListings_AndOtherEmployeeIdReturns403()
    {
        await using var factory = new ApiTestFactory();
        using var agentClient = factory.CreateAuthenticatedClient(20, "agent.one", "Agent");

        var mineResponse = await agentClient.GetAsync("/api/Products/mine");
        Assert.Equal(HttpStatusCode.OK, mineResponse.StatusCode);

        var listings = await mineResponse.Content.ReadFromJsonAsync<List<ResultProductAdvertByEmployeeDto>>();
        Assert.NotNull(listings);
        Assert.Single(listings);
        Assert.Equal(20, listings[0].ProductID);

        var otherEmployeeResponse = await agentClient.GetAsync("/api/Products/by-employee/1");
        Assert.Equal(HttpStatusCode.Forbidden, otherEmployeeResponse.StatusCode);
    }

    [Fact]
    public async Task Agent_CannotReadUpdateOrDeleteAnotherAgentsOrUnassignedListing()
    {
        await using var factory = new ApiTestFactory();
        using var agentClient = factory.CreateAuthenticatedClient(20, "agent.one", "Agent");

        var updatePayload = new UpdateProductDto
        {
            Title = "Attempted Tamper",
            Price = 500_000m,
            City = "Istanbul",
            District = "Beykoz",
            Address = "Sample Street",
            CategoryId = 1,
            Type = "For Sale"
        };

        Assert.Equal(HttpStatusCode.Forbidden, (await agentClient.GetAsync("/api/Products/mine/10")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await agentClient.PutAsJsonAsync("/api/Products/mine/10", updatePayload)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await agentClient.DeleteAsync("/api/Products/mine/10")).StatusCode);

        // Unassigned Admin listing (EmployeeID == null) must also return 403.
        Assert.Equal(HttpStatusCode.Forbidden, (await agentClient.GetAsync("/api/Products/mine/30")).StatusCode);
    }

    [Fact]
    public async Task Agent_CanCreateUpdateAndDeleteOwnListing_WithDealForcedFalse()
    {
        await using var factory = new ApiTestFactory();
        using var agentClient = factory.CreateAuthenticatedClient(20, "agent.one", "Agent");

        var createResponse = await agentClient.PostAsJsonAsync("/api/Products/mine", new CreateProductDto
        {
            Title = "New Coastal Studio",
            Price = 42_000m,
            City = "Izmir",
            District = "Urla",
            Address = "10 Harbor Road",
            CategoryId = 1,
            Type = "For Rent",
            DealOfTheDay = true
        });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.False(factory.Products.LastCreatedDealFlag);

        var updateResponse = await agentClient.PutAsJsonAsync("/api/Products/mine/20", new UpdateProductDto
        {
            Title = "Updated Agent One Flat",
            Price = 38_000m,
            City = "Izmir",
            District = "Konak",
            Address = "22 Bay Street",
            CategoryId = 2,
            Type = "For Rent"
        });
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var deleteResponse = await agentClient.DeleteAsync("/api/Products/mine/20");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task UnlinkedAgent_Receives403_OnAgentListingEndpoints()
    {
        await using var factory = new ApiTestFactory();
        using var unlinkedAgent = factory.CreateAuthenticatedClient(21, "agent.unlinked", "Agent");

        Assert.Equal(HttpStatusCode.Forbidden, (await unlinkedAgent.GetAsync("/api/Products/mine")).StatusCode);

        var createResponse = await unlinkedAgent.PostAsJsonAsync("/api/Products/mine", new CreateProductDto
        {
            Title = "Should Fail",
            Price = 500_000m,
            City = "Ankara",
            District = "Cankaya",
            Address = "Test",
            CategoryId = 1,
            Type = "For Sale"
        });
        Assert.Equal(HttpStatusCode.Forbidden, createResponse.StatusCode);
    }
}
