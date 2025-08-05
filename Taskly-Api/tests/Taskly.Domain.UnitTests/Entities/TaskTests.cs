using Bogus;
using FluentAssertions;
using Taskly.Domain.Events;
using Xunit;
using DomainTask = Taskly.Domain.Entities.Task;

namespace Taskly.Domain.UnitTests.Entities;

public class TaskTests
{
    private readonly Faker _faker = new();

    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateDomainTask()
    {
        // Arrange
        var title = _faker.Lorem.Sentence(3);
        var description = _faker.Lorem.Paragraph();

        // Act
        var domainTask = new DomainTask(title, description);

        // Assert
        domainTask.Title.Should().Be(title);
        domainTask.Description.Should().Be(description);
        domainTask.IsCompleted.Should().BeFalse();
        domainTask.CompletedAt.Should().BeNull();
        domainTask.Id.Should().NotBeEmpty();
        domainTask.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        domainTask.UpdatedAt.Should().BeNull(); // New entities have null UpdatedAt until first update
    }

    [Fact]
    public void Constructor_ShouldRaiseTaskCreatedEvent()
    {
        // Arrange
        var title = _faker.Lorem.Sentence(3);
        var description = _faker.Lorem.Paragraph();

        // Act
        var domainTask = new DomainTask(title, description);

        // Assert
        var domainEvents = domainTask.GetDomainEvents();
        domainEvents.Should().HaveCount(1);
        domainEvents.First().Should().BeOfType<TaskCreatedEvent>();
        
        var taskCreatedEvent = (TaskCreatedEvent)domainEvents.First();
        taskCreatedEvent.TaskId.Should().Be(domainTask.Id);
        taskCreatedEvent.Title.Should().Be(title);
    }

    [Fact]
    public void UpdateTitle_WithValidTitle_ShouldUpdateTitle()
    {
        // Arrange
        var domainTask = CreateDomainTask();
        var newTitle = _faker.Lorem.Sentence(3);
        var originalUpdatedAt = domainTask.UpdatedAt;

        // Act
        Thread.Sleep(1); // Ensure UpdatedAt changes
        domainTask.UpdateTitle(newTitle);

        // Assert
        domainTask.Title.Should().Be(newTitle);
        domainTask.UpdatedAt.Should().NotBeNull();
        if (originalUpdatedAt.HasValue)
        {
            domainTask.UpdatedAt.Should().BeAfter(originalUpdatedAt.Value);
        }
    }

    [Fact]
    public void UpdateTitle_WithValidTitle_ShouldRaiseTaskUpdatedEvent()
    {
        // Arrange
        var domainTask = CreateDomainTask();
        domainTask.ClearDomainEvents(); // Clear creation event
        var newTitle = _faker.Lorem.Sentence(3);

        // Act
        domainTask.UpdateTitle(newTitle);

        // Assert
        var domainEvents = domainTask.GetDomainEvents();
        domainEvents.Should().HaveCount(1);
        domainEvents.First().Should().BeOfType<TaskUpdatedEvent>();
        
        var taskUpdatedEvent = (TaskUpdatedEvent)domainEvents.First();
        taskUpdatedEvent.TaskId.Should().Be(domainTask.Id);
        taskUpdatedEvent.Title.Should().Be(newTitle);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateTitle_WithInvalidTitle_ShouldThrowArgumentException(string invalidTitle)
    {
        // Arrange
        var domainTask = CreateDomainTask();

        // Act & Assert
        var act = () => domainTask.UpdateTitle(invalidTitle);
        act.Should().Throw<ArgumentException>()
           .WithMessage("Title cannot be empty*")
           .And.ParamName.Should().Be("title");
    }

    [Fact]
    public void UpdateDescription_WithValidDescription_ShouldUpdateDescription()
    {
        // Arrange
        var domainTask = CreateDomainTask();
        var newDescription = _faker.Lorem.Paragraph();
        var originalUpdatedAt = domainTask.UpdatedAt;

        // Act
        Thread.Sleep(1); // Ensure UpdatedAt changes
        domainTask.UpdateDescription(newDescription);

        // Assert
        domainTask.Description.Should().Be(newDescription);
        domainTask.UpdatedAt.Should().NotBeNull();
        if (originalUpdatedAt.HasValue)
        {
            domainTask.UpdatedAt.Should().BeAfter(originalUpdatedAt.Value);
        }
    }

    [Fact]
    public void UpdateDescription_WithNull_ShouldSetEmptyString()
    {
        // Arrange
        var domainTask = CreateDomainTask();

        // Act
        domainTask.UpdateDescription(null);

        // Assert
        domainTask.Description.Should().Be(string.Empty);
    }

    [Fact]
    public void UpdateDescription_ShouldRaiseTaskUpdatedEvent()
    {
        // Arrange
        var domainTask = CreateDomainTask();
        domainTask.ClearDomainEvents(); // Clear creation event
        var newDescription = _faker.Lorem.Paragraph();

        // Act
        domainTask.UpdateDescription(newDescription);

        // Assert
        var domainEvents = domainTask.GetDomainEvents();
        domainEvents.Should().HaveCount(1);
        domainEvents.First().Should().BeOfType<TaskUpdatedEvent>();
    }

    [Fact]
    public void MarkAsCompleted_WhenNotCompleted_ShouldMarkAsCompleted()
    {
        // Arrange
        var domainTask = CreateDomainTask();
        var originalUpdatedAt = domainTask.UpdatedAt;

        // Act
        Thread.Sleep(1); // Ensure UpdatedAt changes
        domainTask.MarkAsCompleted();

        // Assert
        domainTask.IsCompleted.Should().BeTrue();
        domainTask.CompletedAt.Should().NotBeNull();
        domainTask.CompletedAt!.Value.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        domainTask.UpdatedAt.Should().NotBeNull();
        if (originalUpdatedAt.HasValue)
        {
            domainTask.UpdatedAt.Should().BeAfter(originalUpdatedAt.Value);
        }
    }

    [Fact]
    public void MarkAsCompleted_WhenNotCompleted_ShouldRaiseTaskCompletedEvent()
    {
        // Arrange
        var domainTask = CreateDomainTask();
        domainTask.ClearDomainEvents(); // Clear creation event

        // Act
        domainTask.MarkAsCompleted();

        // Assert
        var domainEvents = domainTask.GetDomainEvents();
        domainEvents.Should().HaveCount(1);
        domainEvents.First().Should().BeOfType<TaskCompletedEvent>();
        
        var taskCompletedEvent = (TaskCompletedEvent)domainEvents.First();
        taskCompletedEvent.TaskId.Should().Be(domainTask.Id);
        taskCompletedEvent.Title.Should().Be(domainTask.Title);
    }

    [Fact]
    public void MarkAsCompleted_WhenAlreadyCompleted_ShouldNotChangeState()
    {
        // Arrange
        var domainTask = CreateDomainTask();
        domainTask.MarkAsCompleted();
        var completedAt = domainTask.CompletedAt;
        var updatedAt = domainTask.UpdatedAt;
        domainTask.ClearDomainEvents();

        // Act
        domainTask.MarkAsCompleted();

        // Assert
        domainTask.IsCompleted.Should().BeTrue();
        domainTask.CompletedAt.Should().Be(completedAt);
        domainTask.UpdatedAt.Should().Be(updatedAt);
        domainTask.GetDomainEvents().Should().BeEmpty();
    }

    [Fact]
    public void MarkAsIncomplete_WhenCompleted_ShouldMarkAsIncomplete()
    {
        // Arrange
        var domainTask = CreateDomainTask();
        domainTask.MarkAsCompleted();
        var originalUpdatedAt = domainTask.UpdatedAt;

        // Act
        Thread.Sleep(1); // Ensure UpdatedAt changes
        domainTask.MarkAsIncomplete();

        // Assert
        domainTask.IsCompleted.Should().BeFalse();
        domainTask.CompletedAt.Should().BeNull();
        domainTask.UpdatedAt.Should().NotBeNull();
        if (originalUpdatedAt.HasValue)
        {
            domainTask.UpdatedAt.Should().BeAfter(originalUpdatedAt.Value);
        }
    }

    [Fact]
    public void MarkAsIncomplete_WhenCompleted_ShouldRaiseTaskUpdatedEvent()
    {
        // Arrange
        var domainTask = CreateDomainTask();
        domainTask.MarkAsCompleted();
        domainTask.ClearDomainEvents(); // Clear previous events

        // Act
        domainTask.MarkAsIncomplete();

        // Assert
        var domainEvents = domainTask.GetDomainEvents();
        domainEvents.Should().HaveCount(1);
        domainEvents.First().Should().BeOfType<TaskUpdatedEvent>();
    }

    [Fact]
    public void MarkAsIncomplete_WhenNotCompleted_ShouldNotChangeState()
    {
        // Arrange
        var domainTask = CreateDomainTask();
        var originalUpdatedAt = domainTask.UpdatedAt;
        domainTask.ClearDomainEvents();

        // Act
        domainTask.MarkAsIncomplete();

        // Assert
        domainTask.IsCompleted.Should().BeFalse();
        domainTask.CompletedAt.Should().BeNull();
        domainTask.UpdatedAt.Should().Be(originalUpdatedAt);
        domainTask.GetDomainEvents().Should().BeEmpty();
    }

    private DomainTask CreateDomainTask()
    {
        return new DomainTask(_faker.Lorem.Sentence(3), _faker.Lorem.Paragraph());
    }
}
