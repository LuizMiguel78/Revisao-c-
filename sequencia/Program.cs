using System;

class Program
{
    static void Main()
    {
        int a = 0, b = 1;

        Console.Write(a + " " + b + " ");

        for (int i = 3; i <= 15; i++)
        {
            int proximo = a + b;
            Console.Write(proximo + " ");

            a = b;
            b = proximo;
        }
    }
}