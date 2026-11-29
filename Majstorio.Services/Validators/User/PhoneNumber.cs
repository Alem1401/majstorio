using System.Text.RegularExpressions;
using Majstorio.Services.Database.Configurations;

namespace Majstorio.Services.Validators.User;

internal static class PhoneNumber
{
    public const string Message =
        "Phone number can contain 6 to 20 digits, spaces, / or -, with an optional leading +, for example +387 61 123 456.";

    public static bool IsValid(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return true;

        var text = phone.Trim();
        return text.Length <= ColumnLengths.Phone
            && Regex.IsMatch(text, @"^\+?[0-9 /-]+$")
            && text.Count(char.IsAsciiDigit) is >= 6 and <= 20;
    }
}
