using AuthService.Domain.Entities;
using AuthService.Domain.Exceptions;
using FluentAssertions;
using Xunit;

namespace AuthService.Test.Domain;

public class UserTests
{
    [Fact]
    public void Create_WithValidEmail_ShouldCreateUser()
    {
        // Act
        var user = User.Create("test@example.com");

        // Assert
        user.Should().NotBeNull();
        user.Email.Should().Be("test@example.com");
        user.UserName.Should().Be("test@example.com");
        user.UserStatus.Should().Be(AuthService.Domain.ValueObjects.UserStatus.Active);
        user.IsRegistrationCompleted.Should().BeFalse();
        user.IsSocial.Should().BeFalse();
    }

    [Fact]
    public void Create_WithEmptyEmail_ShouldThrowException()
    {
        // Act
        var act = () => User.Create("");

        // Assert
        act.Should().Throw<AuthDomainException>()
            .WithMessage("Email is required");
    }

    [Fact]
    public void Create_WithOptionalParameters_ShouldSetProperties()
    {
        // Act
        var user = User.Create(
            "test@example.com",
            firstName: "John",
            lastName: "Doe",
            configurationId: 1,
            isParentSiteUser: false);

        // Assert
        user.FirstName.Should().Be("John");
        user.LastName.Should().Be("Doe");
        user.ConfigurationId.Should().Be(1);
        user.IsParentSiteUser.Should().BeFalse();
    }
}


