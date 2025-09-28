using GitHubRestApiDemo;
using GitHubRestApiDemo.Handler;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddTransient<LoggingDelegatingHandler>();

//name client gh-client
builder.Services.AddHttpClient("gh-client", httpClient =>
{
    httpClient.BaseAddress = new Uri("https://api.github.com/");
    httpClient.DefaultRequestHeaders.Add("User-Agent", "GitHubRestApiDemoApp");
}).AddHttpMessageHandler<LoggingDelegatingHandler>(); 

//typed client
builder.Services.AddHttpClient<GithubClient>(httpClient =>
{
    httpClient.BaseAddress = new Uri("https://api.github.com/");
    httpClient.DefaultRequestHeaders.Add("User-Agent", "GitHubRestApiDemoApp");
}).AddHttpMessageHandler<LoggingDelegatingHandler>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};


app.MapGet("/user-with-nameclient", async (string apiKey, IHttpClientFactory httpClientFactory) =>
{


    if (string.IsNullOrEmpty(apiKey))
    {
        return Results.BadRequest("API key is required");
    };


    using var httpClient = httpClientFactory.CreateClient("gh-client");
    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);


    try
    {
        var response = await httpClient.GetAsync("user");
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return Results.Ok(content);
    }
    catch (HttpRequestException ex)
    {
        return Results.Problem(ex.Message);
    }
}).WithName("GetGitHubUserName");

app.MapGet("/user-with-typedclient", async (string apiKey, GithubClient githubClient) =>
{


    if (string.IsNullOrEmpty(apiKey))
    {
        return Results.BadRequest("API key is required");
    }

    try
    {
        var response = await githubClient.GetUserAsync(apiKey);
        if (response is null)
        {
            return Results.Problem("Error fetching user");
        }

        return Results.Ok(response);
    }
    catch (HttpRequestException ex)
    {
        return Results.Problem(ex.Message);
    }
}).WithName("GetGitHubUserType");

app.MapGet("/repository-with-nameclient", async (string apiKey, IHttpClientFactory httpClientFactory)=>
{

    if (string.IsNullOrEmpty(apiKey))
    {
        return Results.BadRequest("API key is required");
    };

    try
    {
        var httpClient = httpClientFactory.CreateClient("gh-client");
        httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
        httpClient.DefaultRequestHeaders.Add("User-Agent", "GitHubRestApiDemoApp");

        var response = await httpClient.GetAsync("user/repos?sort=updated&per_page=10&direction=desc");
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        return Results.Ok(content);


    }
    catch (Exception)
    {

        return Results.Problem("Error fetching repositories");
    } 

}).WithName("GetGitHubUserRepoName") ;

app.MapGet("/repository-with-typeclient", async (string apiKey, GithubClient githubClient) =>
{

    if (string.IsNullOrEmpty(apiKey))
    {
        return Results.BadRequest("API key is required");
    }
    ;

    try
    {


        var response = await githubClient.GetRepositoriesAsync(apiKey);
        if (response is null)
        {
            return Results.Problem("Error fetching repositories");
        }

        return Results.Ok(response);

    }
    catch (Exception ex)
    {

        return Results.Problem("Error fetching repositories");
    }

}).WithName("GetGitHubUserRepoType");



app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
