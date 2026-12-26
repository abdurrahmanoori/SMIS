using Npgsql;

namespace SMIS.Infrastructure.Server.Context;

internal static class PostgreSqlConnectionString
{
    public static string Configure(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Configure the PostgreSQL connection using ConnectionStrings__DefaultConnection.");

        NpgsqlConnectionStringBuilder builder;
        try
        {
            builder = new NpgsqlConnectionStringBuilder(connectionString);
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException("DefaultConnection must be a valid PostgreSQL connection string.");
        }

        if (string.IsNullOrWhiteSpace(builder.Host) || string.IsNullOrWhiteSpace(builder.Database))
            throw new InvalidOperationException("The PostgreSQL connection requires a host and database.");

        return builder.ConnectionString;
    }
}
