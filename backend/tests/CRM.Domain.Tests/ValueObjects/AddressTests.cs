using CRM.Domain.ValueObjects;

namespace CRM.Domain.Tests.ValueObjects;

public class AddressTests
{
    [Fact]
    public void Create_ValidAddress_ReturnsAddress()
    {
        var address = Address.Create("123 Main St", "Springfield", "IL", "62701", "US");

        Assert.Equal("123 Main St", address.Street);
        Assert.Equal("Springfield", address.City);
        Assert.Equal("IL", address.State);
        Assert.Equal("62701", address.PostalCode);
        Assert.Equal("US", address.Country);
    }

    [Theory]
    [InlineData("", "City", "State", "12345", "US")]
    [InlineData("   ", "City", "State", "12345", "US")]
    public void Create_EmptyStreet_ThrowsArgumentException(string street, string city, string state, string postal, string country)
    {
        Assert.Throws<ArgumentException>(() => Address.Create(street, city, state, postal, country));
    }

    [Fact]
    public void Create_EmptyCity_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Address.Create("123 Main St", "", "IL", "62701", "US"));
    }

    [Fact]
    public void Create_EmptyCountry_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Address.Create("123 Main St", "Springfield", "IL", "62701", ""));
    }

    [Fact]
    public void Create_TrimsWhitespace()
    {
        var address = Address.Create("  123 Main St  ", "  Springfield  ", "IL", "62701", "US");

        Assert.Equal("123 Main St", address.Street);
        Assert.Equal("Springfield", address.City);
    }

    [Fact]
    public void GetFullAddress_ReturnsFormattedString()
    {
        var address = Address.Create("123 Main St", "Springfield", "IL", "62701", "US");

        Assert.Equal("123 Main St, Springfield, IL 62701, US", address.GetFullAddress());
    }

    [Fact]
    public void Equals_SameValues_ReturnsTrue()
    {
        var a = Address.Create("123 Main St", "Springfield", "IL", "62701", "US");
        var b = Address.Create("123 Main St", "Springfield", "IL", "62701", "US");

        Assert.Equal(a, b);
    }

    [Fact]
    public void Equals_DifferentStreet_ReturnsFalse()
    {
        var a = Address.Create("123 Main St", "Springfield", "IL", "62701", "US");
        var b = Address.Create("456 Oak Ave", "Springfield", "IL", "62701", "US");

        Assert.NotEqual(a, b);
    }
}
