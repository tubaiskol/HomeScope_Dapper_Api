using HomeScope_Dapper_Api.Models.DapperContext;
using HomeScope_Dapper_Api.Repositories.CategoryRepository;
using HomeScope_Dapper_Api.Repositories.ProductRepository;
using HomeScope_Dapper_Api.Repositories.ServiceRepository;
using HomeScope_Dapper_Api.Repositories.WhoWeAreRepository;
using HomeScope_Dapper_Api.Repositories.BottomGridRepository;
using HomeScope_Dapper_Api.Repositories.PopularLocationRepository;
using HomeScope_Dapper_Api.Repositories.TestimonialRepository;
using HomeScope_Dapper_Api.Repositories.EmployeeRepository;
using HomeScope_Dapper_Api.Repositories.StatisticsRepository;
using HomeScope_Dapper_Api.Repositories.ContactRepository;
using HomeScope_Dapper_Api.Repositories.ToDoListRepository;
using HomeScope_Dapper_Api.Hubs;


var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true);
}

// Add services to the container.
builder.Services.AddSwaggerGen();
builder.Services.AddTransient<Context>();
builder.Services.AddTransient<ICategoryRepository, CategoryRepository>();
builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<IWhoWeAreRepository, WhoWeAreRepository>();
builder.Services.AddTransient<IServiceRepository, ServiceRepository>();
builder.Services.AddTransient<IBottomGridRepository, BottomGridRepository>();
builder.Services.AddTransient<IPopularLocationRepository, PopularLocationRepository>();
builder.Services.AddTransient<ITestimonialRepository, TestimonialRepository>();
builder.Services.AddTransient<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddTransient<IStatisticsRepository, StatisticsRepository>();
builder.Services.AddTransient<IContactRepository, ContactRepository>();
builder.Services.AddTransient<IToDoListRepository, ToDoListRepository>();

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("CorsPolicy", policy =>
    {
        policy.AllowAnyHeader().AllowAnyMethod().SetIsOriginAllowed((host)=>true).AllowCredentials();
    });
});

builder.Services.AddHttpClient();
builder.Services.AddSignalR();
builder.Services.AddSingleton<LiveNotifications>();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("CorsPolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHub<SignalRHub>("/signalrHub");

app.Run();
