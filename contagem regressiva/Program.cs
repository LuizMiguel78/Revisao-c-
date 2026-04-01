internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Informe um valor");
        int num = int.Parse(Console.ReadLine());

        for (int i = num; i >= 1; i--)
        {
            Console.WriteLine(i);
        }
    }
}