using System.Net;
using System.Net.Http.Json;
using HomeScope_Dapper_Api.DTOs.LoginDTOs;

namespace HomeScope_Dapper_Api.Tests;

public class AccountAndFavoritesTests
{
    [Fact]
    public async Task Account_UserCanReadOwnProfile_AndReceives403ForAnotherUserId()
    {
        await using var factory = new ApiTestFactory();
        using var memberClient = factory.CreateAuthenticatedClient(30, "member.one", "Member");

        var meResponse = await memberClient.GetAsync("/api/Account/me");
        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);
        var profile = await meResponse.Content.ReadFromJsonAsync<AccountProfileDto>();
        Assert.Equal(30, profile?.UserId);

        Assert.Equal(HttpStatusCode.OK, (await memberClient.GetAsync("/api/Account/30")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await memberClient.GetAsync("/api/Account/10")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await memberClient.GetAsync("/api/Account/me?userId=10")).StatusCode);
    }

    [Fact]
    public async Task Favorites_AreStrictlyScopedPerAuthenticatedUser()
    {
        await using var factory = new ApiTestFactory();
        using var memberOne = factory.CreateAuthenticatedClient(30, "member.one", "Member");
        using var memberTwo = factory.CreateAuthenticatedClient(31, "member.two", "Member");

        Assert.Equal(HttpStatusCode.NoContent, (await memberOne.PostAsync("/api/Favorites/20", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await memberOne.PostAsync("/api/Favorites/9999", null)).StatusCode);

        var memberOneIds = await memberOne.GetFromJsonAsync<List<int>>("/api/Favorites/mine/ids");
        var memberTwoIds = await memberTwo.GetFromJsonAsync<List<int>>("/api/Favorites/mine/ids");

        Assert.NotNull(memberOneIds);
        Assert.Contains(20, memberOneIds);
        Assert.NotNull(memberTwoIds);
        Assert.Empty(memberTwoIds);

        // Member Two deleting product 20 must not affect Member One's saved property.
        Assert.Equal(HttpStatusCode.NoContent, (await memberTwo.DeleteAsync("/api/Favorites/20")).StatusCode);
        var memberOneIdsAfter = await memberOne.GetFromJsonAsync<List<int>>("/api/Favorites/mine/ids");
        Assert.Contains(20, memberOneIdsAfter!);
    }
}
