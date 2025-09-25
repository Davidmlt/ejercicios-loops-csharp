namespace ejemplowhile;

class Program
{
    static void Main(string[] args)
    {
        int n, con = 0;

        Console.WriteLine("Ingrese un numero");
        n = int.Parse(Console.ReadLine());

        while (n != 0)
        {
            con++;
            Console.WriteLine("Ingrese un numero");
            n = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Usted ingreso " + con + " nros");
    }
}
