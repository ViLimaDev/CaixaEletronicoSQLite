using Microsoft.Data.Sqlite;


namespace CaixaEletronico.Data
{
    public class DatabaseInitializer
    {
        public static void Initialize()
        {
            using var connection = Database.GetConnection();
            using var command = connection.CreateCommand();

            // SQLite não possui um tipo DateTime nativo.
            // As datas são armazenadas como TEXT no formato ISO 8601.
            command.CommandText =
                @"
                CREATE TABLE IF NOT EXISTS Contas
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,

                    NumeroConta INTEGER UNIQUE NOT NULL,

                    NomeTitular TEXT NOT NULL,

                    Saldo REAL NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS Transacoes
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,

                    ContaOrigem INTEGER,

                    ContaDestino INTEGER,

                    Tipo INTEGER NOT NULL,

                    Valor REAL NOT NULL,

                    Data TEXT NOT NULL,

                    FOREIGN KEY (ContaOrigem)
                    REFERENCES Contas(Id),

                    FOREIGN KEY (ContaDestino)
                    REFERENCES Contas(Id)
                );
                ";
            command.ExecuteNonQuery();
        }
    }
}