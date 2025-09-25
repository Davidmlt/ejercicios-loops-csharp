namespace ejercicio5;

class Program
{
    static void Main(string[] args)
    {
        //Hacer un programa que solicite 20 números y 
        // luego emitir por pantalla el máximo de los números pares y 
        // el mínimo de los números impares.

        int n, par = 0, impar = 0, max = 0, min = 0, cont = 0;

        for (int x = 0; x < 20; x++)
        {
            Console.WriteLine("Ingrese un numero: ");
            n = int.Parse(Console.ReadLine());

            if (n % 2 == 0 && cont == 0)
            {
                max = n;
                cont++;
            }
            else if (n % 2 != 0 && min == 0)
            {
                min = n;
            }

            if (n % 2 == 0)
            {
                par = n;
            }
            else
            {
                impar = n;
            }

            if (max < par)
            {
                max = par;
            }
            else if (min > impar)
            {
                min = impar;
            }

        }

        Console.WriteLine("El mayor de los numeros pares es: " + max);
        Console.WriteLine("El menor de los numeros impares es: " + min);
    }
}
