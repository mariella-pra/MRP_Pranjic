namespace MRP.Repositories;

using System.Data;

using Npgsql;

// PostgreSQL connection
internal static class Db
{
    // must match docker-compose.yml, can be overridden with the environment variable MRP_DB
    public const string DefaultConnectionString = "Host=localhost;Port=5432;Database=mrp;Username=mrp;Password=mrp";

    public static string ConnectionString
    {
        get { return Environment.GetEnvironmentVariable("MRP_DB") ?? DefaultConnectionString; }
    }

    public static IDbConnection GetConnection()
    {
        NpgsqlConnection cn = new(ConnectionString);
        cn.Open();

        return cn;
    }
    
    // opens a connection and counts the users, throws if Postgres is not reachable or if the tables do not exist
    public static int CountUsers()
    {
        using IDbConnection cn = GetConnection();
        using IDbCommand cmd = cn.CreateCommand("SELECT COUNT(*) FROM users");

        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}