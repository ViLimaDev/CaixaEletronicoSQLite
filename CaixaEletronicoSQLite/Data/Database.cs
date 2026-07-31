using Microsoft.Data.Sqlite;

namespace CaixaEletronico.Data
{
    public class Database
    {
        private static readonly string ConnectionString = "Data Source=CaixaEletronico.db";

        public static SqliteConnection GetConnection() 
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = 
                "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();
            return connection;
        }
    }
}