using System;

public class SalarioMensal
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Calculadora de Salário Mensal");

        // Solicita o valor da hora de trabalho
        Console.Write("Digite o valor da hora de trabalho: ");
        double valorHora = double.Parse(Console.ReadLine());

        // Solicita o número de horas trabalhadas no mês
        Console.Write("Digite o número de horas trabalhadas no mês: ");
        double horasTrabalhadas = double.Parse(Console.ReadLine());

        // Calcula o salário bruto
        double salarioMensal = valorHora * horasTrabalhadas;

        // Mostra o resultado
        Console.WriteLine("O salário mensal é: " + salarioMensal.ToString("C"));

        Console.ReadKey(); // Mantém a janela aberta até que uma tecla seja pressionada
    }
}
