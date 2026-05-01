using CRM.Domain.ValueObjects;

namespace CRM.Domain.Tests.ValueObjects;

public class PhoneTests
{
    [Theory]
    [InlineData("+15551234567", "+15551234567")]
    [InlineData("5551234567", "5551234567")]
    [InlineData("+1 (555) 123-4567", "+15551234567")]
    [InlineData("555.123.4567", "5551234567")]
    public void Create_ValidPhone_ReturnsNormalizedPhone(string input, string expected)
    {
        var phone = Phone.Create(input);

        Assert.NotNull(phone);
        Assert.Equal(expected, phone.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_EmptyOrNull_ThrowsArgumentException(string? input)
    {
        Assert.Throws<ArgumentException>(() => Phone.Create(input!));
    }

    [Theory]
    [InlineData("123")]
    [InlineData("abc")]
    [InlineData("+1234567890123456")]
    public void Create_InvalidFormat_ThrowsArgumentException(string input)
    {
        Assert.Throws<ArgumentException>(() => Phone.Create(input));
    }

    [Fact]
    public void Equals_SameValue_ReturnsTrue()
    {
        var a = Phone.Create("+15551234567");
        var b = Phone.Create("+15551234567");

        Assert.Equal(a, b);
    }

    [Fact]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var a = Phone.Create("+15551234567");
        var b = Phone.Create("+15559999999");

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        var phone = Phone.Create("+15551234567");

        Assert.Equal("+15551234567", phone.ToString());
    }
}
