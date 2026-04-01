internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Informe a quantidade de notas");
        int num = int.Parse(Console.ReadLine());
        double media = 0;
        double notas = 0;
        for (int i = 1; i < num + 1; i++)
        {
            Console.WriteLine($"Informe a sua {i}° nota");

            notas = double.Parse(Console.ReadLine());

            media += notas;
        }
        double resultado = media / num;
        Console.WriteLine($"A média é {resultado}");

    }
}