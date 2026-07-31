using CaixaEletronico.Data;
using CaixaEletronico.Models;

namespace CaixaEletronico.Repositories
{
    public class ContaRepository : IContaRepository
    {
        public void CadastrarConta(Conta conta)
        {
            using var connection = Database.GetConnection();

            using var command = connection.CreateCommand();

            command.CommandText =
                @"INSERT INTO Contas
                (
                    NumeroConta,
                    NomeTitular,
                    Saldo
                )
                VALUES
                (
                    @numeroConta,
                    @nomeTitular,
                    @saldo
                )
                ";
            command.Parameters.AddWithValue(
                "@numeroConta",
                conta.NumeroConta
            );
            
            command.Parameters.AddWithValue(
                "@nomeTitular",
                conta.NomeTitular
            );

            // SQLite utiliza REAL para armazenar valores numéricos.
            command.Parameters.AddWithValue(
                "@saldo",
                Convert.ToDouble(conta.Saldo)
            );
            
            command.ExecuteNonQuery();
        }

        public int? ObterUltimoNumeroConta()
        {
            using var connection = Database.GetConnection();

            using var command = connection.CreateCommand();

            command.CommandText =
                @" SELECT MAX(numeroConta)
                FROM Contas
                ";

            var resultado = command.ExecuteScalar();

            if (resultado == DBNull.Value)
            {
                return null;
            }

            return Convert.ToInt32(resultado);
        }

        public Conta? BuscarPorNumeroConta(
            int numeroConta
        )

        {
            using var connection = Database.GetConnection();

            using var command = connection.CreateCommand();

            command.CommandText =
                @"
                SELECT
                    id,
                    NumeroConta,
                    NomeTitular,
                    Saldo
                FROM Contas
                WHERE NumeroConta = @numeroConta
                ";

            command.Parameters.AddWithValue(
                "@numeroConta",
                numeroConta
                );

            using var reader = command.ExecuteReader();
            
            if (!reader.Read())
            {
                return null; 
            }

            int id = reader.GetInt32(
                reader.GetOrdinal("Id")
            );

            int numeroContaBanco = reader.GetInt32(
                reader.GetOrdinal("NumeroConta")
            );
                
            string nomeTitular = reader.GetString(
                reader.GetOrdinal("NomeTitular")
            );
            
            // SQLite armazena valores numéricos como REAL.
            // Convertendo para decimal para manter a precisão das operações financeiras.
            decimal saldo = Convert.ToDecimal(
                    reader.GetDouble(
                        reader.GetOrdinal("Saldo")
                    )
                );

            return new Conta(
                id,
                numeroContaBanco,
                nomeTitular,
                saldo
            );
            
        }

        public void AtualizarSaldo(Conta conta)
        {
            using var connection = Database.GetConnection();

            using var command = connection.CreateCommand();

            command.CommandText =
                @"UPDATE Contas
                SET Saldo = @saldo
                WHERE NumeroConta = @numeroConta";

            // SQLite utiliza REAL para representar valores numéricos.
            command.Parameters.AddWithValue(
                "@saldo",
                Convert.ToDouble(conta.Saldo)
            );

            command.Parameters.AddWithValue(
                "@numeroConta",
                conta.NumeroConta
            );

            command.ExecuteNonQuery();
        }
    }
}