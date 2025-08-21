using System;

class Program
{
    static void Main()
    {
        // Solicita os valores ao usuário
        Console.Write("Digite o primeiro valor: ");
        string input1 = Console.ReadLine();
        Console.Write("Digite o segundo valor: ");
        string input2 = Console.ReadLine();

        // Exibe os valores antes da troca
        Console.WriteLine($"\nAntes da troca:\nValor 1 = {input1}\nValor 2 = {input2}");
