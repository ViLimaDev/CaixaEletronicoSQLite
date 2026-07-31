using CaixaEletronico.Data;
using CaixaEletronico.Models;
using CaixaEletronico.Models.Enums;
using System.Globalization;

namespace CaixaEletronico.Repositories
{
    public class TransacaoRepository : ITransacaoRepository
    {
        public void Registrar(Transacao transacao)
        {
            using var connection = Database.GetConnection();

            using var command = connection.CreateCommand();

            command.CommandText =
            @"
            INSERT INTO Transacoes
            (
                ContaOrigem,
                ContaDestino,
                Tipo,
                Valor,
                Data
            )

            VALUES
            (
                @contaOrigem,
                @contaDestino,
                @tipo,
                @valor,
                @data
            )
            ";

            command.Parameters.AddWithValue(
                "@contaOrigem",
                transacao.ContaOrigemId
                    ?? (object)DBNull.Value
            );

            command.Parameters.AddWithValue(
                "@contaDestino",
                transacao.ContaDestinoId
                    ?? (object)DBNull.Value
            );

            command.Parameters.AddWithValue(
                "@tipo",
                (int)transacao.Tipo
            );

            // SQLite utiliza REAL para armazenar valores numéricos.
            command.Parameters.AddWithValue(
                "@valor",
                Convert.ToDouble(transacao.Valor)
            );

            // Armazena a data no formato ISO 8601 ("O"),
            // garantindo que ela possa ser reconstruída corretamente
            // independentemente da cultura do sistema.
            command.Parameters.AddWithValue(
                "@data",
                transacao.Data.ToString("O")
            );

            command.ExecuteNonQuery();
        }

        public List<Transacao> BuscarPorContaId(int idConta)
        {
            List<Transacao> transacoes = new();

            using var connection = Database.GetConnection();
            using var command = connection.CreateCommand();

            command.CommandText =
                @"
                    SELECT
                    t.Id,
                    origem.NumeroConta AS NumeroContaOrigem,
                    destino.NumeroConta AS NumeroContaDestino,
                    t.Tipo,
                    t.Valor,
                    t.Data

                    FROM Transacoes t

                    LEFT JOIN Contas origem
                    ON t.ContaOrigem = origem.Id

                    LEFT JOIN Contas destino
                    ON t.ContaDestino = destino.Id

                    WHERE 
                    t.ContaOrigem = @idConta
                    OR t.ContaDestino = @idConta

                    ORDER BY Data DESC
                ";

            command.Parameters.AddWithValue(
                "@idConta",
                idConta
            );


            using var reader = command.ExecuteReader();


            while (reader.Read())
            {
                int idIndex = reader.GetOrdinal("Id");
                int origemIndex = reader.GetOrdinal("NumeroContaOrigem");
                int destinoIndex = reader.GetOrdinal("NumeroContaDestino");
                int tipoIndex = reader.GetOrdinal("Tipo");
                int valorIndex = reader.GetOrdinal("Valor");
                int dataIndex = reader.GetOrdinal("Data");

                int id = reader.GetInt32(idIndex);


                int? contaOrigem =
                    reader.IsDBNull(origemIndex)
                        ? null
                        : reader.GetInt32(origemIndex);


                int? contaDestino = 
                    reader.IsDBNull(destinoIndex)
                    ? null
                    : reader.GetInt32(destinoIndex);


                TipoTransacao tipo =
                    (TipoTransacao)reader.GetInt32(tipoIndex);

                // SQLite armazena valores numéricos como REAL.
                // Convertendo para decimal para manter a precisão das operações financeiras.
                decimal valor = Convert.ToDecimal(
                    reader.GetDouble(valorIndex)
                );

                // Lê a data utilizando o mesmo formato ISO 8601 usado na gravação.
                DateTime data = DateTime.ParseExact(
                    reader.GetString(dataIndex),
                    "O",
                    CultureInfo.InvariantCulture
                );


                Transacao transacao = new Transacao(
                    id,
                    contaOrigem,
                    contaDestino,
                    tipo,
                    valor,
                    data,
                    "Historico"
                );


                transacoes.Add(transacao);
            }


            return transacoes;
        }
    }
}
