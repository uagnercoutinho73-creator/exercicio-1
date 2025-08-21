public class Program
{
    private static double temperaturaC;

    public static void Main(string[] agr)
    {

        double temperatutaC, resultado;

        Console.Write("Escreva uma temperatura: /n");
        temperaturaC = double.Parse(Console.ReadLine());


        resultado = temperaturaC * 1.8 + 32;

        Console.WriteLine(" o valor da temperatura é:" + temperaturaC);


    }

}