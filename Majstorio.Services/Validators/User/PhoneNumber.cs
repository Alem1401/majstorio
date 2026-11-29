using System.Text.RegularExpressions;
using Majstorio.Services.Database.Configurations;

namespace Majstorio.Services.Validators.User;

// The one phone rule, used by registration, user editing and the own profile.
internal static class PhoneNumber
{
    public const string Message =
        "Phone number can contain 6 to 20 digits, spaces, / or -, with an optional leading +, for example +387 61 123 456.";

    // The phone number is optional. Otherwise: an optional leading "+", then only digits, spaces, "/" and "-".
    // The 6 to 20 limit counts digits, so "------" is not a number.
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
