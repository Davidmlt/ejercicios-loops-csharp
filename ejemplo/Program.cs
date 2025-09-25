namespace ejemplo;

class Program
{
    static void Main(string[] args)
    {
        //CICLO FOR

        int n , promedio, suma = 0;

        for (int x = 0; x < 5; x++)
        {
            Console.WriteLine("Ingrese la nota: ");
            n = int.Parse(Console.ReadLine());

            suma += n;
        }
        promedio = suma / 5;
        Console.WriteLine("El promedio de las notas es " + promedio);
    }
}
