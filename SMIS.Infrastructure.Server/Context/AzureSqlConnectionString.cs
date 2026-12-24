using Microsoft.Data.SqlClient;

namespace SMIS.Infrastructure.Server.Context;

internal static class AzureSqlConnectionString
{
    public static string Configure(string connectionString)
    {
        if (!connectionString.Contains(".database.windows.net", StringComparison.OrdinalIgnoreCase))
            return connectionString;

        var builder = new SqlConnectionStringBuilder(connectionString);
        var host = builder.DataSource.Split(',')[0].Trim();
        if (!host.EndsWith(".database.windows.net", StringComparison.OrdinalIgnoreCase))
            return connectionString;

        // Allow serverless databases time to resume without replaying EF transactions.
        builder.ConnectTimeout = Math.Max(builder.ConnectTimeout, 60);
        if (!builder.ShouldSerialize("Connect Retry Count"))
            builder.ConnectRetryCount = 3;
        if (!builder.ShouldSerialize("Connect Retry Interval"))
            builder.ConnectRetryInterval = 10;

        return builder.ConnectionString;
    }
}
