using System.Net;
using System.Net.Http.Json;
using HomeScope_Dapper_Api.DTOs.ContactDTOs;

namespace HomeScope_Dapper_Api.Tests;

public class ContactEndpointTests
{
    [Fact]
    public async Task PostContact_ValidPayload_Returns201AndTrimsFields()
    {
        await using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Contact", new CreateContactDto
        {
            Name = "  Alex Morgan  ",
            Email = "  alex@example.com  ",
            Subject = "  Viewing Request  ",
            Message = "  Interested in a weekend viewing.  "
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Single(factory.Contacts.Created);
        Assert.Equal("Alex Morgan", factory.Contacts.Created[0].Name);
        Assert.Equal("alex@example.com", factory.Contacts.Created[0].Email);
        Assert.Equal("Viewing Request", factory.Contacts.Created[0].Subject);
        Assert.NotEqual(default, factory.Contacts.Created[0].SendDate);
    }

    [Fact]
    public async Task PostContact_InvalidPayload_Returns400ValidationProblem()
    {
        await using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Contact", new CreateContactDto
        {
            Name = "",
            Email = "not-an-email",
            Subject = "",
            Message = ""
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(factory.Contacts.Created);
    }
}
