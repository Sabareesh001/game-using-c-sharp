using System.Data;
using Npgsql;
namespace Data
{
    public class DatabaseConnection
    {
        private static DatabaseConnection? _instance;

        private static string ConnectionString { get; set; } = "Host=localhost;Port=5432;Database=game;Username=postgres;Password=root";

        private DatabaseConnection()
        {
        }

        public static DatabaseConnection GetInstance()
        {
            _instance ??= new DatabaseConnection();
            return _instance;
        }

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }
    }
}