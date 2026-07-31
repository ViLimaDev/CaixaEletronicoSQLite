using CaixaEletronico.Models;
using CaixaEletronico.Services;
using CaixaEletronico.Utils;

namespace CaixaEletronico.Menus
{
    public class MenuPrincipal
    {
        private readonly ContaService _contaService;

        public MenuPrincipal(ContaService contaService)
        {
            _contaService = contaService;
        }

        public void Executar()
        {
            string? opcao;

            do
            {
                ConsoleHelper.LimparTela();

                MostrarMenu();

                opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        CriarConta();
                        break;

                    case "2":
                        Depositar();
                        break;

                    case "3":
                        Sacar();
                        break;

                    case "4":
                        Transferir();
                        break;

                    case "5":
                        ConsultarSaldo();
                        break;

                    case "6":
                        ConsultarHistorico();
                        break;

                    case "0":
                        IniciarOperacao("Caixa Eletrônico");

                        Console.WriteLine("Obrigado por utilizar o Caixa Eletrônico.");
                        Console.WriteLine();
                        Console.WriteLine("Até logo!");
                        break;

                    default:
                        ConsoleFormatter.MostrarErro(
                            "Opção inválida."
                        );
                        break;
                }

                if (opcao != "0")
                {
                    ConsoleHelper.Pausar();
                }

            }
            while (opcao != "0");

        }

        private void MostrarMenu()
        {
            ConsoleFormatter.MostrarTitulo("Caixa Eletrônico");

            Console.WriteLine("1 - Criar Conta");
            Console.WriteLine("2 - Depositar");
            Console.WriteLine("3 - Sacar");
            Console.WriteLine("4 - Transferir");
            Console.WriteLine("5 - Consultar Saldo");
            Console.WriteLine("6 - Consultar Histórico");
            Console.WriteLine("\n0 - Sair");

            Console.WriteLine();
            Console.Write("Escolha uma opção: ");
        }
        private void IniciarOperacao(string titulo)
        {
            ConsoleHelper.LimparTela();

            ConsoleFormatter.MostrarTitulo(titulo);
        }
        private void CriarConta()
        {
            IniciarOperacao("Criar Conta");

            string nomeTitular = InputHelper.LerTexto(
                "Nome do titular: "
            );

            try
            {
                Conta conta =
                    _contaService.CadastrarConta(nomeTitular);


                ConsoleHelper.LimparTela();


                ConsoleFormatter.MostrarTitulo("Conta Criada");

                Console.WriteLine(
                    "Conta criada com sucesso!"
                );


                Console.WriteLine();


                ConsoleFormatter.MostrarConta(conta);
            }
            catch (Exception ex)
            {
                ConsoleFormatter.MostrarErro(ex.Message);
            }
        }
        private void Depositar()
        {
            IniciarOperacao("Depósito");

            int numeroConta = InputHelper.LerInteiro(
                "Número da conta: "
            );

            decimal valor = InputHelper.LerDecimal(
                "Valor do depósito: "
            );


            try
            {
                _contaService.Depositar(numeroConta, valor);

                ConsoleFormatter.MostrarSucesso(
                    "\nDepósito realizado com sucesso!"
                );
            }
            catch (Exception ex)
            {
                ConsoleFormatter.MostrarErro(ex.Message);
            }
        }
        private void Sacar()
        {
            IniciarOperacao("Saque");

            int numeroConta = InputHelper.LerInteiro(
                "Número da conta: "
            );

            decimal valor = InputHelper.LerDecimal(
                "Valor do saque: "
            );


            try
            {
                _contaService.Sacar(numeroConta, valor);

                ConsoleFormatter.MostrarSucesso(
                    "\nSaque realizado com sucesso!"
                );
            }
            catch (Exception ex)
            {
                ConsoleFormatter.MostrarErro(ex.Message);
            }
        }
        private void Transferir()
        {
            IniciarOperacao("Transferencia");

            int numeroContaOrigem = InputHelper.LerInteiro(
                "Conta de origem: "
            );

            int numeroContaDestino = InputHelper.LerInteiro(
                "Conta destino: "
            );

            decimal valor = InputHelper.LerDecimal(
                "Valor da transferência: "
            );


            try
            {
                _contaService.Transferir(
                    numeroContaOrigem,
                    numeroContaDestino,
                    valor
                );

                ConsoleFormatter.MostrarSucesso(
                    "\nTransferência realizada com sucesso!"
                );
            }
            catch (Exception ex)
            {
                ConsoleFormatter.MostrarErro(ex.Message);
            }
        }
        private void ConsultarSaldo()
        {
            IniciarOperacao("Consultar Saldo");

            int numeroConta = InputHelper.LerInteiro(
                "Número da conta: "
            );

            try
            {
                Conta conta =
                    _contaService.ConsultarSaldo(numeroConta);

                ConsoleHelper.LimparTela();

                ConsoleFormatter.MostrarTitulo("Consultar Saldo");

                ConsoleFormatter.MostrarSaldo(conta);
            }
            catch (Exception ex)
            {
                ConsoleFormatter.MostrarErro(ex.Message);
            }
        }
        private void ConsultarHistorico()
        {
            IniciarOperacao("Extrato");

            int numeroConta = InputHelper.LerInteiro(
                "Número da conta: "
            );

            ConsoleHelper.LimparTela();

            ConsoleFormatter.MostrarTitulo("Extrato");

            try
            {
                List<Transacao> historico =
                    _contaService.BuscarHistorico(numeroConta);

                ConsoleFormatter.MostrarHistorico(
                    historico,
                    numeroConta
                );
            }
            catch (Exception ex)
            {
                ConsoleFormatter.MostrarErro(ex.Message);
            }
        }

    }
}