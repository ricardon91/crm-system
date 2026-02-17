using System.Text.RegularExpressions;

namespace CRM.Domain.ValueObjects;

public class Phone
{
    public string Value { get; private set; }

    private Phone(string value)
    {
        Value = value;
    }

    public static Phone Create(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone cannot be empty");

        var cleaned = CleanPhone(phone);

        if (!IsValidPhone(cleaned))
            throw new ArgumentException("Invalid phone format");

        return new Phone(cleaned);
    }

    private static string CleanPhone(string phone)
    {
        return Regex.Replace(phone, @"[^\d+]", "");
    }

    private static bool IsValidPhone(string phone)
    {
        return Regex.IsMatch(phone, @"^\+?[\d]{8,15}$");
    }

    public override string ToString() => Value;

    public override bool Equals(object? obj)
    {
        if (obj is not Phone other) return false;
        return Value == other.Value;
    }

    public override int GetHashCode() => Value.GetHashCode();
}
