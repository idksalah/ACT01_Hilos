
using System;
using System.Threading;

class Ej2
{
    // metodo que muestra los numeros
    static void MostrarNumeros(int inicio)
    {
        for (int i = inicio; i <= 10; i += 2)
        {
            // mostramos el nombre del hilo y el numero
            Console.WriteLine($"{Thread.CurrentThread.Name}: {i}");

            // esperamos 100 milisegundos
            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        // creamos los dos hilos
        Thread pares = new Thread(() => MostrarNumeros(0));
        Thread impares = new Thread(() => MostrarNumeros(1));

        // ponemos nombre a los hilos
        pares.Name = "pares";
        impares.Name = "impares";

        // iniciamos los hilos
        pares.Start();
        impares.Start();

        // esperamos a que terminen
        pares.Join();
        impares.Join();

        Console.WriteLine("Fin");
    }
}
