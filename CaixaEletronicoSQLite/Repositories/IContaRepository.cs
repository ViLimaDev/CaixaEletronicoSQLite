using CaixaEletronico.Models;

namespace CaixaEletronico.Repositories
{
    public interface IContaRepository
    {
        void CadastrarConta(Conta conta);
        int? ObterUltimoNumeroConta();
        Conta? BuscarPorNumeroConta(int numeroConta);
        void AtualizarSaldo(Conta conta);
    }
}
