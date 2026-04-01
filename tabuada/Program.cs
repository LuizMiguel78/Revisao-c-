using System;

class Program
{
    static void Main()
    {
        string[] arquivos = {
            "pares",
            "contagem regressiva",
            "Soma intervalo",
            "fatorial",
            "media",
            "Potenciação",
            "escada",
            "Primo",
            "sequencia"
        };

        Console.Write("Digite um número inteiro de 1 a 9: ");
        if (int.TryParse(Console.ReadLine(), out int numero) && numero >= 1 && numero <= arquivos.Length)
        {
            for (int i = 0; i < arquivos.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {arquivos[i]}");
            }

            Console.WriteLine($"\nVocê escolheu: {arquivos[numero - 1]}");
            switch (numero)
            {
                case 1: Pares(); break;
                case 2: ContagemRegressiva(); break;
                case 3: SomaIntervalo(); break;
                case 4: Fatorial(); break;
                case 5: Media(); break;
                case 6: Potenciacao(); break;
                case 7: Escada(); break;
                case 8: Primo(); break;
                case 9: Sequencia(); break;
            }
        }
        else
        {
            Console.WriteLine("Número inválido. Por favor, digite um número de 1 a 9.");
        }
    }

    static void Pares()
    {
        for (int i = 0; i < 50; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }

    static void ContagemRegressiva()
    {
        Console.WriteLine("Informe um valor");
        int num = int.Parse(Console.ReadLine());

        for (int i = num; i >= 1; i--)
        {
            Console.WriteLine(i);
        }
    }

    static void SomaIntervalo()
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

    static void Fatorial()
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

    static void Media()
    {
        Console.WriteLine("Informe a qauntidade de notas");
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

    static void Potenciacao()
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

    static void Escada()
    {
        Console.Write("Digite o número de linhas: ");
        int x = int.Parse(Console.ReadLine());

        for (int i = 1; i <= x; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }

    static void Primo()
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

    static void Sequencia()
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
        Console.WriteLine();
    }
}
