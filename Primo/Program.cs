using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite um número: ");
        int num = int.Parse(Console.ReadLine());

        bool ehPrimo = true;

        if (num <= 1)
        {
            ehPrimo = false;
        }
        else
        {
            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    ehPrimo = false;
                    break;
                }
            }
        }

        if (ehPrimo)
        {
            Console.WriteLine("O número é primo.");
        }
        else
        {
            Console.WriteLine("O número não é primo.");
        }
    }
}