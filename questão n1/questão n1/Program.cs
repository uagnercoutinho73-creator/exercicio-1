using System;

public class Soma
{
    public static void Main(string[] args)
    {
        int num1, num2, soma;

        Console.WriteLine("Digite o primeiro número inteiro:");
        num1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Digite o segundo número inteiro:");
        num2 = Convert.ToInt32(Console.ReadLine());

        soma = num1 + num2;

        Console.WriteLine("A soma dos dois números é: " + soma);
    }
}