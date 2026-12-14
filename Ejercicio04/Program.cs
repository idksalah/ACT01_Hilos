
using System;
using System.Threading;

class Ej4
{
    static void Main()
    {
        // creamos un hilo que espera 500 milisegundos
        Thread t = new Thread(() => Thread.Sleep(500));

        // estado antes de iniciar el hilo
        Console.WriteLine(t.ThreadState);

        // comprobamos si el hilo esta vivo antes de iniciarlo
        Console.WriteLine(t.IsAlive);

        // iniciamos el hilo
        t.Start();

        // estado despues de iniciar
        Console.WriteLine(t.ThreadState);

        // esperamos 100 milisegundos en el main
        Thread.Sleep(100);

        // mostramos el estado del hilo
        Console.WriteLine(t.ThreadState);

        // esperamos a que termine el hilo
        t.Join();

        // mostramos el estado final
        Console.WriteLine(t.ThreadState);

        // comprobamos si el hilo sigue vivo
        Console.WriteLine(t.IsAlive);
    }
}
