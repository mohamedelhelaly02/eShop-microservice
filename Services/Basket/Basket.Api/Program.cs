using Asp.Versioning;
using Basket.Application;
using Basket.Infrastructure;
using Common.Logging;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog(Logging.ConfigureLogger);

builder.Services.AddControllers();

builder.Services.AddOpenApi("v1", options => options.ShouldInclude = description => description.GroupName == "v1");
builder.Services.AddOpenApi("v2", options => options.ShouldInclude = description => description.GroupName == "v2");
builder.Services.AddOpenApi("v3", options => options.ShouldInclude = description => description.GroupName == "v3");

builder.Services.AddBasketApplication(builder.Configuration);
builder.Services.AddBasketInfrastructure(builder.Configuration);

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;

    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new QueryStringApiVersionReader("api-version"),
        new HeaderApiVersionReader("X-Version"),
        new MediaTypeApiVersionReader("ver"));

    options.ReportApiVersions = true;
})
    .AddMvc()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

WebApplication app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "Basket API v1");
    options.SwaggerEndpoint("/openapi/v2.json", "Basket API v2");
    options.SwaggerEndpoint("/openapi/v3.json", "Basket API v3");
});

app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Ok("Basket API is running."));

app.Run();
