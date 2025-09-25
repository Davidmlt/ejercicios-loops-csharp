namespace ejemplodowhile;

class Program
{
    static void Main(string[] args)
    {
        int n;

        do
        {
            Console.WriteLine("Ingrese un numero");
            n = int.Parse(Console.ReadLine());
            
        } while (n != 0);
    }
}
