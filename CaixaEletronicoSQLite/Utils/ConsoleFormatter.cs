using CaixaEletronico.Models;
using CaixaEletronico.Models.Enums;

namespace CaixaEletronico.Utils
{
    public static class ConsoleFormatter
    {
        public static void MostrarTitulo(string titulo)
        {
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine($"              {titulo.ToUpper()}");
            Console.WriteLine("==========================================");
            Console.WriteLine();
        }
        public static void MostrarSeparador()
        {
            Console.WriteLine("------------------------------------------");
        }
        public static void MostrarConta(Conta conta)
        {
            Console.WriteLine($"Número da Conta : {conta.NumeroConta}");
            Console.WriteLine($"Titular         : {conta.NomeTitular}");
            Console.WriteLine($"Saldo Atual     : R$ {conta.Saldo:F2}");
        }
        public static void MostrarHistorico(
            List<Transacao> historico,
            int numeroConta
        )
        {
            if (historico.Count == 0)
            {
                Console.WriteLine("Nenhuma transação encontrada.");
                return;
            }


            foreach (Transacao transacao in historico)
            {
                MostrarSeparador();

                Console.WriteLine(
                    $"Data : {transacao.Data:dd/MM/yyyy HH:mm}"
                );


                if (transacao.Tipo == TipoTransacao.Transferencia)
                {
                    MostrarTransferencia(transacao, numeroConta);
                }
                else
                {
                    MostrarTransacaoSimples(transacao);
                }


                Console.WriteLine();

                MostrarSeparador();
                Console.WriteLine();
            }
        }
        public static void MostrarSaldo(Conta conta)
        {
            Console.WriteLine($"Número da Conta : {conta.NumeroConta}");

            Console.WriteLine($"Titular         : {conta.NomeTitular}");
            Console.WriteLine();

            Console.WriteLine($"Saldo Atual     : R$ {conta.Saldo:F2}");
        }

        private static void MostrarTransacaoSimples(
            Transacao transacao
        )
        {
            Console.WriteLine(
                $"Operação : {transacao.Tipo}"
            );

            Console.WriteLine(
                $"Valor    : R$ {transacao.Valor:F2}"
            );
        }

        private static void MostrarTransferencia(
            Transacao transacao,
            int numeroConta
        )
        {
            if (transacao.NumeroContaOrigem == numeroConta)
            {
                Console.WriteLine(
                    "Operação : Transferência enviada"
                );

                Console.WriteLine(
                    $"Valor    : R$ {transacao.Valor:F2}"
                );

                Console.WriteLine(
                    $"Destino  : {transacao.NumeroContaDestino}"
                );

                return;
            }


            Console.WriteLine(
                "Operação : Transferência recebida"
            );

            Console.WriteLine(
                $"Valor    : R$ {transacao.Valor:F2}"
            );

            Console.WriteLine(
                $"Origem   : {transacao.NumeroContaOrigem}"
            );
        }

        public static void MostrarErro(string mensagem)
        {
            ConsoleHelper.LimparTela();

            MostrarTitulo("Erro");

            Console.WriteLine(mensagem);
            Console.WriteLine();
        }

        public static void MostrarSucesso(string mensagem)
        {
            Console.WriteLine(mensagem);
            Console.WriteLine();
        }
    }
}