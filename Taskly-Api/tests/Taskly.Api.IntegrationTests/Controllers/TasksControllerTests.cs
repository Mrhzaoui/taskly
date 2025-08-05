using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Bogus;
using FluentAssertions;
using Taskly.Application.DTOs;
using Taskly.Application.Tasks.Commands.CreateTask;
using Taskly.Application.Tasks.Commands.UpdateTask;
using Xunit;
using DomainTask = Taskly.Domain.Entities.Task;

namespace Taskly.Api.IntegrationTests.Controllers;

public class TasksControllerTests : IntegrationTestBase
{
    private readonly Faker _faker;
    private readonly JsonSerializerOptions _jsonOptions;

    public TasksControllerTests(TasklyWebApplicationFactory factory) : base(factory)
    {
        _faker = new Faker();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    [Fact]
    public async System.Threading.Tasks.Task GetAllTasks_WhenNoTasks_ShouldReturnEmptyList()
    {
        // Act
        var response = await Client.GetAsync("/api/tasks");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskDto>>(_jsonOptions);
        tasks.Should().NotBeNull();
        tasks.Should().BeEmpty();
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateTask_WithValidData_ShouldReturnCreatedTask()
    {
        // Arrange
        var command = new CreateTaskCommand(
            _faker.Lorem.Sentence(3),
            _faker.Lorem.Paragraph()
        );

        // Act
        var response = await Client.PostAsJsonAsync("/api/tasks", command, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdTask = await response.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);
        
        createdTask.Should().NotBeNull();
        createdTask!.Id.Should().NotBeEmpty();
        createdTask.Title.Should().Be(command.Title);
        createdTask.Description.Should().Be(command.Description);
        createdTask.IsCompleted.Should().BeFalse();
        createdTask.CompletedAt.Should().BeNull();
        createdTask.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain($"/api/tasks/{createdTask.Id}");
    }

    [Fact]
    public async System.Threading.Tasks.Task CreateTask_WithInvalidData_ShouldReturnBadRequest()
    {
        // Arrange
        var command = new CreateTaskCommand("", _faker.Lorem.Paragraph()); // Empty title

        // Act
        var response = await Client.PostAsJsonAsync("/api/tasks", command, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetTaskById_WithExistingId_ShouldReturnTask()
    {
        // Arrange
        var createCommand = new CreateTaskCommand(
            _faker.Lorem.Sentence(3),
            _faker.Lorem.Paragraph()
        );
        var createResponse = await Client.PostAsJsonAsync("/api/tasks", createCommand, _jsonOptions);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);

        // Act
        var response = await Client.GetAsync($"/api/tasks/{createdTask!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var task = await response.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);
        
        task.Should().NotBeNull();
        task!.Id.Should().Be(createdTask.Id);
        task.Title.Should().Be(createdTask.Title);
        task.Description.Should().Be(createdTask.Description);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetTaskById_WithNonExistentId_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/tasks/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateTask_WithValidData_ShouldReturnUpdatedTask()
    {
        // Arrange
        var createCommand = new CreateTaskCommand(
            _faker.Lorem.Sentence(3),
            _faker.Lorem.Paragraph()
        );
        var createResponse = await Client.PostAsJsonAsync("/api/tasks", createCommand, _jsonOptions);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);

        var updateCommand = new UpdateTaskCommand(
            createdTask!.Id,
            _faker.Lorem.Sentence(4),
            _faker.Lorem.Paragraph(),
            true
        );

        // Act
        var response = await Client.PutAsJsonAsync($"/api/tasks/{createdTask.Id}", updateCommand, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedTask = await response.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);
        
        updatedTask.Should().NotBeNull();
        updatedTask!.Id.Should().Be(createdTask.Id);
        updatedTask.Title.Should().Be(updateCommand.Title);
        updatedTask.Description.Should().Be(updateCommand.Description);
        updatedTask.IsCompleted.Should().BeTrue();
        updatedTask.CompletedAt.Should().NotBeNull();
        updatedTask.UpdatedAt.Should().BeAfter(updatedTask.CreatedAt);
    }

    [Fact]
    public async System.Threading.Tasks.Task UpdateTask_WithNonExistentId_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var updateCommand = new UpdateTaskCommand(
            nonExistentId,
            _faker.Lorem.Sentence(3),
            _faker.Lorem.Paragraph(),
            false
        );

        // Act
        var response = await Client.PutAsJsonAsync($"/api/tasks/{nonExistentId}", updateCommand, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteTask_WithExistingId_ShouldReturnNoContent()
    {
        // Arrange
        var createCommand = new CreateTaskCommand(
            _faker.Lorem.Sentence(3),
            _faker.Lorem.Paragraph()
        );
        var createResponse = await Client.PostAsJsonAsync("/api/tasks", createCommand, _jsonOptions);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);

        // Act
        var response = await Client.DeleteAsync($"/api/tasks/{createdTask!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify task is deleted
        var getResponse = await Client.GetAsync($"/api/tasks/{createdTask.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async System.Threading.Tasks.Task DeleteTask_WithNonExistentId_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync($"/api/tasks/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async System.Threading.Tasks.Task GetAllTasks_WithMultipleTasks_ShouldReturnAllTasks()
    {
        // Arrange
        var task1Command = new CreateTaskCommand(_faker.Lorem.Sentence(3), _faker.Lorem.Paragraph());
        var task2Command = new CreateTaskCommand(_faker.Lorem.Sentence(3), _faker.Lorem.Paragraph());
        var task3Command = new CreateTaskCommand(_faker.Lorem.Sentence(3), _faker.Lorem.Paragraph());

        await Client.PostAsJsonAsync("/api/tasks", task1Command, _jsonOptions);
        await Client.PostAsJsonAsync("/api/tasks", task2Command, _jsonOptions);
        await Client.PostAsJsonAsync("/api/tasks", task3Command, _jsonOptions);

        // Act
        var response = await Client.GetAsync("/api/tasks");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskDto>>(_jsonOptions);
        
        tasks.Should().NotBeNull();
        tasks!.Should().HaveCount(3);
        tasks.Should().OnlyContain(t => !t.IsCompleted);
    }

    [Fact]
    public async System.Threading.Tasks.Task TaskWorkflow_CreateUpdateComplete_ShouldWorkEndToEnd()
    {
        // 1. Create a task
        var createCommand = new CreateTaskCommand(
            "Learn Clean Architecture",
            "Study the principles and implement them"
        );
        var createResponse = await Client.PostAsJsonAsync("/api/tasks", createCommand, _jsonOptions);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);

        createdTask.Should().NotBeNull();
        createdTask!.IsCompleted.Should().BeFalse();

        // 2. Update the task
        var updateCommand = new UpdateTaskCommand(
            createdTask.Id,
            "Learn Clean Architecture - Updated",
            "Study the principles and implement them in .NET",
            false
        );
        var updateResponse = await Client.PutAsJsonAsync($"/api/tasks/{createdTask.Id}", updateCommand, _jsonOptions);
        var updatedTask = await updateResponse.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);

        updatedTask.Should().NotBeNull();
        updatedTask!.Title.Should().Be("Learn Clean Architecture - Updated");
        updatedTask.Description.Should().Be("Study the principles and implement them in .NET");

        // 3. Mark as completed
        var completeCommand = new UpdateTaskCommand(
            createdTask.Id,
            updatedTask.Title,
            updatedTask.Description,
            true
        );
        var completeResponse = await Client.PutAsJsonAsync($"/api/tasks/{createdTask.Id}", completeCommand, _jsonOptions);
        var completedTask = await completeResponse.Content.ReadFromJsonAsync<TaskDto>(_jsonOptions);

        completedTask.Should().NotBeNull();
        completedTask!.IsCompleted.Should().BeTrue();
        completedTask.CompletedAt.Should().NotBeNull();
        completedTask.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

        // 4. Verify in the list
        var listResponse = await Client.GetAsync("/api/tasks");
        var allTasks = await listResponse.Content.ReadFromJsonAsync<List<TaskDto>>(_jsonOptions);
        
        allTasks.Should().ContainSingle(t => t.Id == createdTask.Id && t.IsCompleted);
    }
}
