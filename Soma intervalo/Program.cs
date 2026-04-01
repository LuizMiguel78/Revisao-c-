internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Informe o primeiro valor");
        int num1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Informe o segundo valor");
        int num2 = int.Parse(Console.ReadLine());
        int soma = 0;
        for (int i = num1; i <= num2; i++)
        {
            soma += i;
        }
        Console.WriteLine(soma);
    }
}