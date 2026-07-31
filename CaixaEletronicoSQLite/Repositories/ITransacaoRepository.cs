using CaixaEletronico.Models;

namespace CaixaEletronico.Repositories
{
    public interface ITransacaoRepository
    {
        void Registrar(Transacao transacao);
        List<Transacao> BuscarPorContaId(int idConta);
    }
}
