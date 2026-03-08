using TareaLogica;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese orden de la matriz:");
        int n = int.Parse(Console.ReadLine() ?? "0");

        MatrizCuadrada matriz = new MatrizCuadrada(n);

        Console.WriteLine();
        matriz.MostrarMatriz();

        Console.WriteLine();
        Console.WriteLine("La sumatoria es: " + matriz.Sumatoria);
        Console.WriteLine("El valor máximo es: " + matriz.ValorMaximo);
        Console.WriteLine("El valor mínimo es: " + matriz.ValorMinimo);
    }
}