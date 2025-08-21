using System;

public class AntecessorSucessor
{
    public static void Main(string[] args)
    {
        Console.Write("Digite um número inteiro: ");
        int numero = int.Parse(Console.ReadLine());

        int antecessor = numero - 1;
        int sucessor = numero + 1;

        Console.WriteLine("Antecessor: " + antecessor);
        Console.WriteLine("Sucessor: " + sucessor);
    }
}
