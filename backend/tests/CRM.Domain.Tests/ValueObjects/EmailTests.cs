using CRM.Domain.ValueObjects;

namespace CRM.Domain.Tests.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("user@example.com")]
    [InlineData("user.name+tag@sub.domain.org")]
    [InlineData("USER@EXAMPLE.COM")]
    public void Create_ValidEmail_ReturnsEmail(string input)
    {
        var email = Email.Create(input);

        Assert.NotNull(email);
        Assert.Equal(input.ToLowerInvariant().Trim(), email.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_EmptyOrNull_ThrowsArgumentException(string? input)
    {
        Assert.Throws<ArgumentException>(() => Email.Create(input!));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("missing@")]
    [InlineData("@nodomain.com")]
    [InlineData("spaces in@email.com")]
    public void Create_InvalidFormat_ThrowsArgumentException(string input)
    {
        Assert.Throws<ArgumentException>(() => Email.Create(input));
    }

    [Fact]
    public void Create_NormalizesToLowercase()
    {
        var email = Email.Create("User@Example.COM");

        Assert.Equal("user@example.com", email.Value);
    }

    [Fact]
    public void Equals_SameValue_ReturnsTrue()
    {
        var a = Email.Create("user@example.com");
        var b = Email.Create("user@example.com");

        Assert.Equal(a, b);
    }

    [Fact]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var a = Email.Create("a@example.com");
        var b = Email.Create("b@example.com");

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        var email = Email.Create("user@example.com");

        Assert.Equal("user@example.com", email.ToString());
    }
}
