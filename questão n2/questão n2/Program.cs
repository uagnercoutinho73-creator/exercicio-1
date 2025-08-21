using System;

public class MediaAritmetica
{
    public static void Main(string[] args)
    {
        // Declaração das variáveis para armazenar os números
        double numero1;
        double numero2;
        double numero3;
        double media;

        // Leitura do primeiro número
        Console.Write("Por favor, digite o primeiro número decimal: ");
        numero1 = double.Parse(Console.ReadLine());

        // Leitura do segundo número
        Console.Write("Por favor, digite o segundo número decimal: ");
        numero2 = double.Parse(Console.ReadLine());

        // Leitura do terceiro número
        Console.Write("Por favor, digite o terceiro número decimal: ");
        numero3 = double.Parse(Console.ReadLine());

        // Cálculo da média aritmética
        media = (numero1 + numero2 + numero3) / 3.0;

        // Exibição da média
        Console.WriteLine($"A média aritmética dos três números é: {media}");

        // Aguarda uma tecla para fechar o console
        Console.ReadKey();
    }
}
