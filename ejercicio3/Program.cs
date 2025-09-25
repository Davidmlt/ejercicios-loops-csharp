namespace ejercicio3;

class Program
{
    static void Main(string[] args)
    {
        // Hacer un programa que solicite 20 edades y luego calcule el promedio de edad
        //  de aquellas personas mayores a 18 años.

        int edad, promedio = 0, cont = 0;

        for (int x = 0; x < 20; x++)
        {
            Console.WriteLine("Ingrese la edad: ");
            edad = int.Parse(Console.ReadLine());

            if (edad > 18)
            {
                promedio += edad;
                cont++;
            }
        }
        if (promedio != 0)
        {
            promedio /= cont;
        }
        
        Console.WriteLine("En total hay " + cont + " personas,mayores a 18 y el promedio es de: " + promedio);

    }
}
