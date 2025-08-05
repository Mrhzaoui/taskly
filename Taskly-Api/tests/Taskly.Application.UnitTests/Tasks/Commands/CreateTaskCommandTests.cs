using AutoFixture;
using AutoFixture.Xunit2;
using Bogus;
using FluentAssertions;
using Moq;
using Taskly.Application.Tasks.Commands.CreateTask;
using Taskly.Domain.Entities;
using Taskly.Domain.Repositories;
using Xunit;
using DomainTask = Taskly.Domain.Entities.Task;

namespace Taskly.Application.UnitTests.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _mockTaskRepository;
    private readonly CreateTaskCommandHandler _handler;
    private readonly Faker _faker;
    private readonly IFixture _fixture;

    public CreateTaskCommandHandlerTests()
    {
        _mockTaskRepository = new Mock<ITaskRepository>();
        _handler = new CreateTaskCommandHandler(_mockTaskRepository.Object);
        _faker = new Faker();
        _fixture = new Fixture();
    }

    [Theory]
    [AutoData]
    public async System.Threading.Tasks.Task Handle_WithValidCommand_ShouldCreateTaskAndReturnDto(string title, string description)
    {
        // Arrange
        var command = new CreateTaskCommand(title, description);
        var cancellationToken = CancellationToken.None;

        _mockTaskRepository
            .Setup(x => x.AddAsync(It.IsAny<DomainTask>(), cancellationToken))
            .ReturnsAsync((DomainTask task, CancellationToken _) => task);

        // Act
        var result = await _handler.Handle(command, cancellationToken);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(title);
        result.Description.Should().Be(description);
        result.IsCompleted.Should().BeFalse();
        result.CompletedAt.Should().BeNull();
        result.Id.Should().NotBeEmpty();
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

        _mockTaskRepository.Verify(x => x.AddAsync(It.Is<DomainTask>(t => 
            t.Title == title && 
            t.Description == description && 
            !t.IsCompleted), cancellationToken), Times.Once);
    }

    [Fact]
    public async System.Threading.Tasks.Task Handle_WithValidCommand_ShouldCallRepositoryAddAsync()
    {
        // Arrange
        var title = _faker.Lorem.Sentence(3);
        var description = _faker.Lorem.Paragraph();
        var command = new CreateTaskCommand(title, description);
        var cancellationToken = CancellationToken.None;

        _mockTaskRepository
            .Setup(x => x.AddAsync(It.IsAny<DomainTask>(), cancellationToken))
            .ReturnsAsync((DomainTask task, CancellationToken _) => task);

        // Act
        await _handler.Handle(command, cancellationToken);

        // Assert
        _mockTaskRepository.Verify(x => x.AddAsync(It.IsAny<DomainTask>(), cancellationToken), Times.Once);
    }

    [Fact]
    public async System.Threading.Tasks.Task Handle_WhenRepositoryThrows_ShouldPropagateException()
    {
        // Arrange
        var command = new CreateTaskCommand(_faker.Lorem.Sentence(), _faker.Lorem.Paragraph());
        var cancellationToken = CancellationToken.None;
        var expectedException = new InvalidOperationException("Database error");

        _mockTaskRepository
            .Setup(x => x.AddAsync(It.IsAny<DomainTask>(), cancellationToken))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var act = async () => await _handler.Handle(command, cancellationToken);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Database error");
    }
}

public class CreateTaskCommandValidatorTests
{
    private readonly CreateTaskCommandValidator _validator;
    private readonly Faker _faker;

    public CreateTaskCommandValidatorTests()
    {
        _validator = new CreateTaskCommandValidator();
        _faker = new Faker();
    }

    [Fact]
    public void Validate_WithValidCommand_ShouldPass()
    {
        // Arrange
        var command = new CreateTaskCommand(
            _faker.Lorem.Sentence(3),
            _faker.Lorem.Paragraph());

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WithEmptyTitle_ShouldFail(string title)
    {
        // Arrange
        var command = new CreateTaskCommand(title, _faker.Lorem.Paragraph());

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(CreateTaskCommand.Title) && 
                                                 e.ErrorMessage == "Title is required");
    }

    [Fact]
    public void Validate_WithTitleTooLong_ShouldFail()
    {
        // Arrange
        var longTitle = _faker.Random.String(201); // Exceeds 200 character limit
        var command = new CreateTaskCommand(longTitle, _faker.Lorem.Paragraph());

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(CreateTaskCommand.Title) && 
                                                 e.ErrorMessage == "Title must not exceed 200 characters");
    }

    [Fact]
    public void Validate_WithDescriptionTooLong_ShouldFail()
    {
        // Arrange
        var longDescription = _faker.Random.String(1001); // Exceeds 1000 character limit
        var command = new CreateTaskCommand(_faker.Lorem.Sentence(), longDescription);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(CreateTaskCommand.Description) && 
                                                 e.ErrorMessage == "Description must not exceed 1000 characters");
    }

    [Fact]
    public void Validate_WithNullDescription_ShouldPass()
    {
        // Arrange
        var command = new CreateTaskCommand(_faker.Lorem.Sentence(), null);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyDescription_ShouldPass()
    {
        // Arrange
        var command = new CreateTaskCommand(_faker.Lorem.Sentence(), "");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
