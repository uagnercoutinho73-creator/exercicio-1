using System;

public class AreaRetangulo
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Calculadora de Área de Retângulo");

        // Solicita a base do retângulo
        Console.Write("Digite a base do retângulo: ");
        double baseRetangulo = double.Parse(Console.ReadLine());

        // Solicita a altura do retângulo
        Console.Write("Digite a altura do retângulo: ");
        double alturaRetangulo = double.Parse(Console.ReadLine());

        // Calcula a área
        double area = baseRetangulo * alturaRetangulo;

        // Exibe o resultado
        Console.WriteLine("A área do retângulo é: " + area);

        Console.ReadKey(); // Mantém a janela aberta até que uma tecla seja pressionada
    }
}
