using System.Net.Http.Headers;
using HomeScope_Dapper_Api.Repositories.CategoryRepository;
using HomeScope_Dapper_Api.Repositories.ContactRepository;
using HomeScope_Dapper_Api.Repositories.FavoriteRepository;
using HomeScope_Dapper_Api.Repositories.PopularLocationRepository;
using HomeScope_Dapper_Api.Repositories.ProductRepository;
using HomeScope_Dapper_Api.Repositories.StatisticsRepository;
using HomeScope_Dapper_Api.Repositories.TestimonialRepository;
using HomeScope_Dapper_Api.Repositories.UserRepository;
using HomeScope_Dapper_Api.Tools;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HomeScope_Dapper_Api.Tests;

public sealed class ApiTestFactory : WebApplicationFactory<Program>
{
    public const string TestSigningKey = "HomeScopeTestSigningKey_AtLeast32BytesLong_2026!";

    public InMemoryProductRepository Products { get; } = new();
    public InMemoryContactRepository Contacts { get; } = new();
    public InMemoryFavoriteRepository Favorites { get; }

    public ApiTestFactory()
    {
        Favorites = new InMemoryFavoriteRepository(Products);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:SigningKey", TestSigningKey);
        builder.UseSetting("Cors:AllowedOrigins:0", "https://localhost:44395");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IUserRepository>();
            services.RemoveAll<IProductRepository>();
            services.RemoveAll<ICategoryRepository>();
            services.RemoveAll<IFavoriteRepository>();
            services.RemoveAll<IContactRepository>();
            services.RemoveAll<IStatisticsRepository>();
            services.RemoveAll<ITestimonialRepository>();
            services.RemoveAll<IPopularLocationRepository>();

            services.AddSingleton<IUserRepository>(new InMemoryUserRepository());
            services.AddSingleton<IProductRepository>(Products);
            services.AddSingleton<ICategoryRepository>(new InMemoryCategoryRepository());
            services.AddSingleton<IFavoriteRepository>(Favorites);
            services.AddSingleton<IContactRepository>(Contacts);
            services.AddSingleton<IStatisticsRepository>(new InMemoryStatisticsRepository());
            services.AddSingleton<ITestimonialRepository>(new InMemoryTestimonialRepository());
            services.AddSingleton<IPopularLocationRepository>(new InMemoryPopularLocationRepository());
        });
    }

    public HttpClient CreateAuthenticatedClient(int userId, string userName, string role)
    {
        var token = JwtTokenGenerator.GenerateToken(new GetCheckAppUserViewModel
        {
            Id = userId,
            UserName = userName,
            Role = role,
            IsExist = true
        }, TestSigningKey);

        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
        return client;
    }
}
