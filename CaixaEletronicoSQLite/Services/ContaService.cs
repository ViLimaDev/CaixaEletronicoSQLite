using CaixaEletronico.Models;
using CaixaEletronico.Models.Enums;
using CaixaEletronico.Repositories;
using CaixaEletronicoSQLite.Utils;

namespace CaixaEletronico.Services
{
    public class ContaService
    {
        private readonly IContaRepository _contaRepository;
        private readonly ITransacaoRepository _transacaoRepository;


        public ContaService(
            IContaRepository contaRepository,
            ITransacaoRepository transacaoRepository)
        {
            _contaRepository = contaRepository;
            _transacaoRepository = transacaoRepository;
        }

        public Conta CadastrarConta(string? nomeTitular)
        {
            Validacoes.ValidarNomeTitular(nomeTitular);

            nomeTitular = Validacoes.NormalizarNome(nomeTitular!);

            int? ultimoNumeroConta = _contaRepository.ObterUltimoNumeroConta();

            // Gera o próximo número de conta a partir da maior conta cadastrada.
            int novoNumeroConta = (ultimoNumeroConta ?? 1000) + 1;

            Conta conta = new Conta(
                novoNumeroConta,
                nomeTitular,
                0
            );

            _contaRepository.CadastrarConta(conta);

            return conta;
        }

        public void Depositar(int numeroConta, decimal valor)
        {
            Validacoes.ValidarValorPositivo(valor);

            Conta conta = ObterConta(numeroConta);

            conta.Depositar(valor);

            _contaRepository.AtualizarSaldo(conta);

            Transacao transacao = new Transacao(
                null,
                conta.Id,
                TipoTransacao.Deposito,
                valor
            );

            _transacaoRepository.Registrar(transacao);
        }

        public void Sacar(int numeroConta, decimal valor)
        {
            Validacoes.ValidarValorPositivo(valor);

            Conta conta = ObterConta(numeroConta);

            if (conta.Saldo < valor)
            {
                throw new ArgumentException(
                    "Saldo insuficiente."
                );
            }

            conta.Sacar(valor);

            _contaRepository.AtualizarSaldo(conta);

            Transacao transacao = new Transacao(
                conta.Id,
                null,
                TipoTransacao.Saque,
                valor
            );

            _transacaoRepository.Registrar(transacao);
        }

        public void Transferir(int numeroContaOrigem, int numeroContaDestino, decimal valor)
        {
            Validacoes.ValidarValorPositivo(valor);


            Conta contaOrigem = ObterConta(numeroContaOrigem);

            Conta contaDestino = ObterConta(numeroContaDestino);

            if (contaOrigem.NumeroConta == contaDestino.NumeroConta)
            {
                throw new ArgumentException(
                    "Não é possível transferir para a mesma conta."
                );
            }


            if (contaOrigem.Saldo < valor)
            {
                throw new ArgumentException(
                    "Saldo insuficiente."
                );
            }


            contaOrigem.Sacar(valor);

            contaDestino.Depositar(valor);


            _contaRepository.AtualizarSaldo(contaOrigem);

            _contaRepository.AtualizarSaldo(contaDestino);

            Transacao transacao = new Transacao(
                contaOrigem.Id,
                contaDestino.Id,
                TipoTransacao.Transferencia,
                valor
            );

            _transacaoRepository.Registrar(transacao);
        }

        public Conta ConsultarSaldo(int numeroConta)
        {
            return ObterConta(numeroConta);
        }

        public List<Transacao> BuscarHistorico(int numeroConta)
        {
            Conta conta = ObterConta(numeroConta);

            return _transacaoRepository.BuscarPorContaId(conta.Id);
        }

        private Conta ObterConta(int numeroConta)
        {
            Conta? contaEncontrada = 
                _contaRepository.BuscarPorNumeroConta(numeroConta);

            if (contaEncontrada == null)
            {
                throw new ArgumentException(
                    $"A conta {numeroConta} não foi encontrada."
                );
            }

            return contaEncontrada;
        }    
    }
}