using CaixaEletronico.Data;
using CaixaEletronico.Menus;
using CaixaEletronico.Repositories;
using CaixaEletronico.Services;

namespace CaixaEletronico
{
    public class Program
    {
        static void Main(string[] args)
        {
            DatabaseInitializer.Initialize();

            IContaRepository contaRepository = new ContaRepository();
            ITransacaoRepository transacaoRepository = new TransacaoRepository();

            ContaService contaService = new ContaService(
                contaRepository,
                transacaoRepository
            );

            MenuPrincipal menu = new MenuPrincipal(contaService);

            menu.Executar();
        }
    }
}