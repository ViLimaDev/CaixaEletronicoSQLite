namespace CaixaEletronicoSQLite.Utils
{
    public class Validacoes
    {
        public static void ValidarNomeTitular(string? nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new Exception(
                    "O nome do titular é obrigatório."
                );
            }

            foreach (char caractere in nome)
            {
                if (char.IsDigit(caractere))
                {
                    throw new Exception(
                        "O nome não pode conter números."
                    );
                }

                if (!char.IsLetter(caractere) &&
                    caractere != ' ' &&
                    caractere != '\'' &&
                    caractere != '-')
                {
                    throw new Exception(
                        "O nome contém caracteres inválidos."
                    );
                }
            }

            if (!nome.Any(char.IsLetter))
            {
                throw new Exception(
                    "O nome deve conter pelo menos uma letra."
                );
            }
        }


        public static string NormalizarNome(string nome)
        {
            return nome.Trim();
        }

        public static void ValidarValorPositivo(decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException(
                    "O valor deve ser positivo."
                );
            }
        }
    }
}
