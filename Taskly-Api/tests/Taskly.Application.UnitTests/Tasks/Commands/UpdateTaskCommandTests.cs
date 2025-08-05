using AutoFixture;
using AutoFixture.Xunit2;
using Bogus;
using FluentAssertions;
using Moq;
using Taskly.Application.Tasks.Commands.UpdateTask;
using Taskly.Domain.Entities;
using Taskly.Domain.Repositories;
using Xunit;
using DomainTask = Taskly.Domain.Entities.Task;

namespace Taskly.Application.UnitTests.Tasks.Commands.UpdateTask;

public class UpdateTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _mockTaskRepository;
    private readonly UpdateTaskCommandHandler _handler;
    private readonly Faker _faker;
    private readonly IFixture _fixture;

    public UpdateTaskCommandHandlerTests()
    {
        _mockTaskRepository = new Mock<ITaskRepository>();
        _handler = new UpdateTaskCommandHandler(_mockTaskRepository.Object);
        _faker = new Faker();
        _fixture = new Fixture();
    }

    [Theory]
    [AutoData]
    public async System.Threading.Tasks.Task Handle_WithValidCommand_ShouldUpdateTaskAndReturnDto(Guid taskId, string newTitle, string newDescription)
    {
        // Arrange
        var existingTask = new DomainTask(_faker.Lorem.Sentence(), _faker.Lorem.Paragraph());
        var command = new UpdateTaskCommand(taskId, newTitle, newDescription, true);
        var cancellationToken = CancellationToken.None;

        _mockTaskRepository
            .Setup(x => x.GetByIdAsync(taskId, cancellationToken))
            .ReturnsAsync(existingTask);

        _mockTaskRepository
            .Setup(x => x.UpdateAsync(It.IsAny<DomainTask>(), cancellationToken))
            .Returns(System.Threading.Tasks.Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, cancellationToken);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(existingTask.Id);
        result.Title.Should().Be(newTitle);
        result.Description.Should().Be(newDescription);
        result.IsCompleted.Should().BeTrue();
        result.CompletedAt.Should().NotBeNull();

        _mockTaskRepository.Verify(x => x.GetByIdAsync(taskId, cancellationToken), Times.Once);
        _mockTaskRepository.Verify(x => x.UpdateAsync(It.Is<DomainTask>(t => 
            t.Title == newTitle && 
            t.Description == newDescription && 
            t.IsCompleted), cancellationToken), Times.Once);
    }

    [Fact]
    public async System.Threading.Tasks.Task Handle_WithNonExistentTask_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var command = new UpdateTaskCommand(taskId, _faker.Lorem.Sentence(), _faker.Lorem.Paragraph(), false);
        var cancellationToken = CancellationToken.None;

        _mockTaskRepository
            .Setup(x => x.GetByIdAsync(taskId, cancellationToken))
            .ReturnsAsync((DomainTask?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, cancellationToken);
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Task with ID {taskId} not found");

        _mockTaskRepository.Verify(x => x.GetByIdAsync(taskId, cancellationToken), Times.Once);
        _mockTaskRepository.Verify(x => x.UpdateAsync(It.IsAny<DomainTask>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async System.Threading.Tasks.Task Handle_MarkingTaskAsCompleted_ShouldSetCompletedAt()
    {
        // Arrange
        var existingTask = new DomainTask(_faker.Lorem.Sentence(), _faker.Lorem.Paragraph());
        var command = new UpdateTaskCommand(Guid.NewGuid(), _faker.Lorem.Sentence(), _faker.Lorem.Paragraph(), true);
        var cancellationToken = CancellationToken.None;

        _mockTaskRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), cancellationToken))
            .ReturnsAsync(existingTask);

        _mockTaskRepository
            .Setup(x => x.UpdateAsync(It.IsAny<DomainTask>(), cancellationToken))
            .Returns(System.Threading.Tasks.Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, cancellationToken);

        // Assert
        result.IsCompleted.Should().BeTrue();
        result.CompletedAt.Should().NotBeNull();
        result.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async System.Threading.Tasks.Task Handle_MarkingCompletedTaskAsIncomplete_ShouldClearCompletedAt()
    {
        // Arrange
        var existingTask = new DomainTask(_faker.Lorem.Sentence(), _faker.Lorem.Paragraph());
        existingTask.MarkAsCompleted(); // Mark as completed first
        
        var command = new UpdateTaskCommand(Guid.NewGuid(), _faker.Lorem.Sentence(), _faker.Lorem.Paragraph(), false);
        var cancellationToken = CancellationToken.None;

        _mockTaskRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), cancellationToken))
            .ReturnsAsync(existingTask);

        _mockTaskRepository
            .Setup(x => x.UpdateAsync(It.IsAny<DomainTask>(), cancellationToken))
            .Returns(System.Threading.Tasks.Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, cancellationToken);

        // Assert
        result.IsCompleted.Should().BeFalse();
        result.CompletedAt.Should().BeNull();
    }
}

public class UpdateTaskCommandValidatorTests
{
    private readonly UpdateTaskCommandValidator _validator;
    private readonly Faker _faker;

    public UpdateTaskCommandValidatorTests()
    {
        _validator = new UpdateTaskCommandValidator();
        _faker = new Faker();
    }

    [Fact]
    public void Validate_WithValidCommand_ShouldPass()
    {
        // Arrange
        var command = new UpdateTaskCommand(
            Guid.NewGuid(),
            _faker.Lorem.Sentence(3),
            _faker.Lorem.Paragraph(),
            _faker.Random.Bool());

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_WithEmptyId_ShouldFail()
    {
        // Arrange
        var command = new UpdateTaskCommand(
            Guid.Empty,
            _faker.Lorem.Sentence(),
            _faker.Lorem.Paragraph(),
            false);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateTaskCommand.Id) && 
                                                 e.ErrorMessage == "Task ID is required");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WithEmptyTitle_ShouldFail(string title)
    {
        // Arrange
        var command = new UpdateTaskCommand(
            Guid.NewGuid(),
            title,
            _faker.Lorem.Paragraph(),
            false);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateTaskCommand.Title) && 
                                                 e.ErrorMessage == "Title is required");
    }

    [Fact]
    public void Validate_WithTitleTooLong_ShouldFail()
    {
        // Arrange
        var longTitle = _faker.Random.String(201); // Exceeds 200 character limit
        var command = new UpdateTaskCommand(
            Guid.NewGuid(),
            longTitle,
            _faker.Lorem.Paragraph(),
            false);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateTaskCommand.Title) && 
                                                 e.ErrorMessage == "Title must not exceed 200 characters");
    }

    [Fact]
    public void Validate_WithDescriptionTooLong_ShouldFail()
    {
        // Arrange
        var longDescription = _faker.Random.String(1001); // Exceeds 1000 character limit
        var command = new UpdateTaskCommand(
            Guid.NewGuid(),
            _faker.Lorem.Sentence(),
            longDescription,
            false);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateTaskCommand.Description) && 
                                                 e.ErrorMessage == "Description must not exceed 1000 characters");
    }
}
