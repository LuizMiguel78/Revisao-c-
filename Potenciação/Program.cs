using System.Runtime.Serialization;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Informe a base");
        int num1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Informe o expoente");
        int num2 = int.Parse(Console.ReadLine());
        int soma = 1;
        
        for (int i = 0; i < num2; i++)
        {
            soma *= num1;
        }
        Console.WriteLine(soma);
    }
}