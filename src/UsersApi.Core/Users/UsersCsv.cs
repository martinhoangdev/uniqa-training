using System.Globalization;
using System.Text;

namespace UsersApi.Core.Users;

/// <summary>CSV export of users: header id,email,created_at, one row per user.</summary>
public static class UsersCsv
{
    public const string Header = "id,email,created_at";

    /// <summary>
    /// Writes the CSV. Dates are UTC in ISO 8601 without fractions (2026-11-19T12:00:00Z),
    /// independent of the culture of the machine.
    /// </summary>
    public static string Write(IEnumerable<User> users)
    {
        ArgumentNullException.ThrowIfNull(users);

        var csv = new StringBuilder().Append(Header).Append('\n');
        foreach (var user in users)
        {
            // Emails are validated addresses without commas or quotes, so no escaping is needed.
            csv.Append(user.Id.ToString(CultureInfo.InvariantCulture))
                .Append(',').Append(user.Email)
                .Append(',').Append(user.CreatedAt.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture))
                .Append('\n');
        }

        return csv.ToString();
    }
}
