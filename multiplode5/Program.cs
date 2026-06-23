using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese un número:");
        int numero = Convert.ToInt32(Console.ReadLine());

        if (numero % 5 == 0)
        {
            Console.WriteLine("El número es múltiplo de 5.");
        }
        else
        {
            Console.WriteLine("El número no es múltiplo de 5.");
        }
    }
}
