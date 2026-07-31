namespace CaixaEletronico.Utils
{
    public static class InputHelper
    {
        public static string LerTexto(string mensagem)
        {
            Console.Write(mensagem);

            string? valor = Console.ReadLine();

            return valor ?? "";
        }


        public static int LerInteiro(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);

                string? entrada = Console.ReadLine();

                if (int.TryParse(entrada, out int resultado))
                {
                    return resultado;
                }

                Console.WriteLine("Digite um número válido.");
            }
        }


        public static decimal LerDecimal(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);

                string? entrada = Console.ReadLine();

                entrada = entrada?.Replace(',', '.');

                if (decimal.TryParse(
                    entrada,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal resultado))
                {
                    return resultado;
                }

                Console.WriteLine("Digite um valor válido.");
            }
        }
    }
}