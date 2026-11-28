using Npgsql;

namespace PersonalFinanceTracker.Data;

public static class DatabaseConnectionString
{
    public static string Resolve(IConfiguration configuration)
    {
        var connectionString = configuration["DATABASE_URL"]
            ?? configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Configure DATABASE_URL or ConnectionStrings:DefaultConnection for PostgreSQL.");
        }

        return connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
               connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)
            ? ConvertUri(connectionString)
            : connectionString;
    }

    private static string ConvertUri(string connectionUri)
    {
        var uri = new Uri(connectionUri);
        var userInfo = uri.UserInfo.Split(':', 2);
        if (userInfo.Length != 2 || string.IsNullOrWhiteSpace(uri.Host))
        {
            throw new InvalidOperationException("DATABASE_URL must include a PostgreSQL user, password, and host.");
        }

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Database = uri.AbsolutePath.Trim('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = Uri.UnescapeDataString(userInfo[1])
        };

        var sslModeValue = uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(parameter => parameter.Split('=', 2))
            .FirstOrDefault(parameter => parameter.Length == 2 &&
                string.Equals(parameter[0], "sslmode", StringComparison.OrdinalIgnoreCase))?
            .ElementAtOrDefault(1);
        if (Enum.TryParse<SslMode>(sslModeValue, true, out var sslMode))
        {
            builder.SslMode = sslMode;
        }

        return builder.ConnectionString;
    }
}
