namespace CaixaEletronico.Models
{
    public class Conta
    {

        public int Id { get; private set; }
        public int NumeroConta { get; private set; }
        public string NomeTitular { get; private set; } = string.Empty;
        public decimal Saldo { get; private set; }

        public Conta(
            int id,
            int numeroConta,
            string nomeTitular,
            decimal saldo)
        {
            Id = id;
            NumeroConta = numeroConta;
            NomeTitular = nomeTitular;
            Saldo = saldo;
        }

        public Conta(
            int numeroConta,
            string nomeTitular,
            decimal saldo)
        {
            NumeroConta = numeroConta;
            NomeTitular = nomeTitular;
            Saldo = saldo;
        }

        public void Depositar(decimal valor)
        {
            Saldo += valor;
        }

        public void Sacar(decimal valor)
        {
            Saldo -= valor;
        }
    }
}
