using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Tests;

public class TodoControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TodoControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace real DB with in-memory
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor != null)
                    services.Remove(descriptor);

                var dbName = "TestDb_" + Guid.NewGuid();
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase(dbName));
            });
        }).CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoTodos()
    {
        var response = await _client.GetAsync("/api/todo");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = await response.Content.ReadFromJsonAsync<List<TodoItem>>();
        Assert.NotNull(items);
        Assert.Empty(items);
    }

    [Fact]
    public async Task Post_CreatesTodo_AndReturnsCreated()
    {
        var newItem = new { Title = "Buy milk", IsCompleted = false };
        var response = await _client.PostAsJsonAsync("/api/todo", newItem);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<TodoItem>();
        Assert.NotNull(created);
        Assert.Equal("Buy milk", created.Title);
        Assert.False(created.IsCompleted);
    }

    [Fact]
    public async Task GetById_ReturnsTodo_WhenExists()
    {
        var newItem = new { Title = "Read book", IsCompleted = false };
        var postResponse = await _client.PostAsJsonAsync("/api/todo", newItem);
        var created = await postResponse.Content.ReadFromJsonAsync<TodoItem>();

        var response = await _client.GetAsync($"/api/todo/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = await response.Content.ReadFromJsonAsync<TodoItem>();
        Assert.Equal("Read book", item!.Title);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenMissing()
    {
        var response = await _client.GetAsync("/api/todo/99999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_UpdatesTodo_WhenExists()
    {
        var newItem = new { Title = "Exercise", IsCompleted = false };
        var postResponse = await _client.PostAsJsonAsync("/api/todo", newItem);
        var created = await postResponse.Content.ReadFromJsonAsync<TodoItem>();

        var update = new { Title = "Exercise", IsCompleted = true };
        var putResponse = await _client.PutAsJsonAsync($"/api/todo/{created!.Id}", update);
        Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTodo_WhenExists()
    {
        var newItem = new { Title = "Clean house", IsCompleted = false };
        var postResponse = await _client.PostAsJsonAsync("/api/todo", newItem);
        var created = await postResponse.Content.ReadFromJsonAsync<TodoItem>();

        var deleteResponse = await _client.DeleteAsync($"/api/todo/{created!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/api/todo/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
