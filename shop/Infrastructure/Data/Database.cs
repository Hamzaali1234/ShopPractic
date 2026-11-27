using Npgsql;
namespace Infrastructure.Data;

public static class Database
{
    private static readonly string connectionString = "Host=localhost;Port=5432;Database=Shop;Username=postgres;Password=2009";
    public static NpgsqlConnection Connection()
    {
        return new NpgsqlConnection(connectionString);
    }
}

