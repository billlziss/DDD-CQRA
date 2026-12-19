using ApiKeyService.Domain.Exceptions;
using ApiKeyService.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace ApiKeyService.Test.Domain;

public class ScopeTests
{
    [Fact]
    public void Create_WithValidActionAndResource_ShouldCreateScope()
    {
        // Act
        var scope = Scope.Create("read", "properties");

        // Assert
        scope.Should().NotBeNull();
        scope.Action.Should().Be("read");
        scope.Resource.Should().Be("properties");
        scope.Value.Should().Be("read:properties");
        scope.IsWildcard.Should().BeFalse();
    }

    [Fact]
    public void From_WithValidString_ShouldCreateScope()
    {
        // Act
        var scope = Scope.From("read:properties");

        // Assert
        scope.Action.Should().Be("read");
        scope.Resource.Should().Be("properties");
        scope.Value.Should().Be("read:properties");
    }

    [Fact]
    public void From_WithEmptyString_ShouldThrowException()
    {
        // Act
        var act = () => Scope.From("");

        // Assert
        act.Should().Throw<ScopeDomainException>()
            .WithMessage("Scope is required");
    }

    [Fact]
    public void From_WithInvalidFormat_ShouldThrowException()
    {
        // Act
        var act = () => Scope.From("invalid");

        // Assert
        act.Should().Throw<ScopeDomainException>()
            .WithMessage("Scope must be in format 'action:resource'");
    }

    [Fact]
    public void From_WithEmptyAction_ShouldThrowException()
    {
        // Act
        var act = () => Scope.From(":properties");

        // Assert
        act.Should().Throw<ScopeDomainException>()
            .WithMessage("Scope action part is required");
    }

    [Fact]
    public void From_WithEmptyResource_ShouldThrowException()
    {
        // Act
        var act = () => Scope.From("read:");

        // Assert
        act.Should().Throw<ScopeDomainException>()
            .WithMessage("Scope resource part is required");
    }

    [Fact]
    public void From_WithWildcardResource_ShouldCreateScope()
    {
        // Act
        var scope = Scope.From("read:*");

        // Assert
        scope.Resource.Should().Be("*");
        scope.IsWildcard.Should().BeTrue();
    }

    [Fact]
    public void From_WithNormalizedInput_ShouldNormalize()
    {
        // Act
        var scope = Scope.From("READ:PROPERTIES");

        // Assert
        scope.Value.Should().Be("read:properties");
        scope.Action.Should().Be("read");
        scope.Resource.Should().Be("properties");
    }

    [Fact]
    public void Satisfies_WithExactMatch_ShouldReturnTrue()
    {
        // Arrange
        var scope1 = Scope.From("read:properties");
        var scope2 = Scope.From("read:properties");

        // Act
        var result = scope1.Satisfies(scope2);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Satisfies_WithAdminWildcard_ShouldReturnTrue()
    {
        // Arrange
        var adminScope = Scope.From("admin:*");
        var requiredScope = Scope.From("read:properties");

        // Act
        var result = adminScope.Satisfies(requiredScope);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Satisfies_WithResourceAdmin_ShouldReturnTrue()
    {
        // Arrange
        var adminScope = Scope.From("admin:properties");
        var requiredScope = Scope.From("read:properties");

        // Act
        var result = adminScope.Satisfies(requiredScope);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Satisfies_WithActionWildcard_ShouldReturnTrue()
    {
        // Arrange
        var wildcardScope = Scope.From("read:*");
        var requiredScope = Scope.From("read:properties");

        // Act
        var result = wildcardScope.Satisfies(requiredScope);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Satisfies_WithNoMatch_ShouldReturnFalse()
    {
        // Arrange
        var scope1 = Scope.From("read:properties");
        var scope2 = Scope.From("write:users");

        // Act
        var result = scope1.Satisfies(scope2);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithValidScope_ShouldReturnTrue()
    {
        // Act
        var result = Scope.IsValid("read:properties");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValid_WithInvalidScope_ShouldReturnFalse()
    {
        // Act
        var result = Scope.IsValid("invalid");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WithEmptyString_ShouldReturnFalse()
    {
        // Act
        var result = Scope.IsValid("");

        // Assert
        result.Should().BeFalse();
    }
}

