using CaixaEletronico.Models.Enums;

namespace CaixaEletronico.Models
{
    public class Transacao
    {
        public int Id { get; set; }

        // Nulo em Depósito
        public int? ContaOrigemId { get; set; }

        // Nulo em Saque
        public int? ContaDestinoId { get; set; }
        public int? NumeroContaOrigem { get; private set; }

        public int? NumeroContaDestino { get; private set; }

        public TipoTransacao Tipo { get; set; }

        public decimal Valor { get; set; }

        public DateTime Data { get; set; }


        public Transacao(
        int? contaOrigem,
        int? contaDestino,
        TipoTransacao tipo,
        decimal valor)
        {
            ContaOrigemId = contaOrigem;
            ContaDestinoId = contaDestino;
            Tipo = tipo;
            Valor = valor;
            Data = DateTime.Now;
        }


        public Transacao(
        int id,
        int? contaOrigem,
        int? contaDestino,
        TipoTransacao tipo,
        decimal valor,
        DateTime data)
        {
            Id = id;

            ContaOrigemId = contaOrigem;
            ContaDestinoId = contaDestino;

            Tipo = tipo;
            Valor = valor;
            Data = data;
        }
        public Transacao(
        int id,
        int? numeroContaOrigem,
        int? numeroContaDestino,
        TipoTransacao tipo,
        decimal valor,
        DateTime data,
        string historico)
        {
            Id = id;

            NumeroContaOrigem = numeroContaOrigem;
            NumeroContaDestino = numeroContaDestino;

            Tipo = tipo;
            Valor = valor;
            Data = data;
        }
    }
}