using System.Net;
using System.Net.Http.Json;
using HomeScope_Dapper_Api.DTOs.ProductDTOs;

namespace HomeScope_Dapper_Api.Tests;

public class ProductSearchTests
{
    [Fact]
    public void Normalize_ClampsPagePageSizeAndWhitelistsSortAndType()
    {
        var raw = new ProductSearchQueryDto
        {
            Q = "  Villa  ",
            Category = "  Villa ",
            City = " Istanbul ",
            Type = "for sale",
            DealsOnly = true,
            Sort = "price; DROP TABLE Product;--",
            Page = -5,
            PageSize = 500
        };

        var normalized = raw.Normalize();

        Assert.Equal("Villa", normalized.Q);
        Assert.Equal("Villa", normalized.Category);
        Assert.Equal("Istanbul", normalized.City);
        Assert.Equal("For Sale", normalized.Type);
        Assert.True(normalized.DealsOnly);
        Assert.Equal("newest", normalized.Sort);
        Assert.Equal(1, normalized.Page);
        Assert.Equal(ProductSearchQueryDto.MaxPageSize, normalized.PageSize);
    }

    [Fact]
    public void Normalize_DropsUnknownListingType_AndAllowsPriceSorts()
    {
        var asc = new ProductSearchQueryDto { Type = "Swap", Sort = "PRICE_ASC", PageSize = 0 }.Normalize();
        var desc = new ProductSearchQueryDto { Type = "For Rent", Sort = "price_desc", Page = 3, PageSize = 12 }.Normalize();

        Assert.Null(asc.Type);
        Assert.Equal("price_asc", asc.Sort);
        Assert.Equal(ProductSearchQueryDto.DefaultPageSize, asc.PageSize);

        Assert.Equal("For Rent", desc.Type);
        Assert.Equal("price_desc", desc.Sort);
        Assert.Equal(3, desc.Page);
        Assert.Equal(12, desc.PageSize);
    }

    [Fact]
    public async Task SearchEndpoint_FiltersAndPaginatesPublicListings()
    {
        await using var factory = new ApiTestFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/Products/search?category=Villa&city=Istanbul&type=For+Sale&dealsOnly=true&sort=price_asc&page=1&pageSize=6");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedProductSearchResultDto>();
        Assert.NotNull(result);
        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal(10, result.Items[0].ProductID);
        Assert.Equal("price_asc", factory.Products.LastNormalizedSearch?.Sort);
        Assert.True(factory.Products.LastNormalizedSearch?.DealsOnly);
    }
}
