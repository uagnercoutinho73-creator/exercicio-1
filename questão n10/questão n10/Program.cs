using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        // Configura para usar ponto ou vírgula como separador decimal, conforme o sistema
        CultureInfo culture = CultureInfo.InvariantCulture;

        // Entrada do valor do produto
        Console.Write("Digite o valor do produto: R$ ");
        double valorProduto = double.Parse(Console.ReadLine(), culture);

        // Entrada do percentual de desconto
        Console.Write("Digite o percentual de desconto (%): ");
        double percentualDesconto = double.Parse(Console.ReadLine(), culture);

        // Cálculo do valor do desconto
        double valorDesconto = valorProduto * (percentualDesconto / 100);

        // Cálculo do valor final com desconto
        double valorFinal = valorProduto - valorDesconto;

        // Exibição dos resultados
        Console.WriteLine($"\nValor do desconto: R$ {valorDesconto:F2}");
        Console.WriteLine($"Valor final com desconto: R$ {valorFinal:F2}");

        // Pausa antes de encerrar
        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}

