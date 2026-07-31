public static class ConsoleHelper
{
    public static void Pausar()
    {
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para continuar...");
        Console.ReadKey(true);
    }

    public static void LimparTela()
    {
        Console.Clear();
    }
}