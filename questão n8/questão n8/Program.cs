using System;

public class Divisao
{
    public static void Main(string[] args)
    {
        // Solicita ao usuário que insira o primeiro número
        Console.Write("Digite o primeiro número inteiro: ");
        int numero1 = int.Parse(Console.ReadLine());

        // Solicita ao usuário que insira o segundo número
        Console.Write("Digite o segundo número inteiro: ");
        int numero2 = int.Parse(Console.ReadLine());

        // Calcula a divisão inteira
        int resultadoInteiro = numero1 / numero2;

        // Calcula a divisão real (com casas decimais)
        double resultadoReal = (double)numero1 / numero2;

        // Exibe os resultados
        Console.WriteLine("Resultado da divisão inteira: " + resultadoInteiro);
        Console.WriteLine("Resultado da divisão real: " + resultadoReal);
    }
}
