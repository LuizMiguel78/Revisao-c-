internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Informe um valor");
        int num = int.Parse(Console.ReadLine());
        int fatorial = 1;
        for (int i = num; i >= 1; i--)
        {
            fatorial *= i;
        }
        Console.WriteLine(fatorial);
    }
}