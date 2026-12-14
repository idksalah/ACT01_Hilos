
using System;
using System.Threading;

class Ej8
{
    static int saldo = 0;
    static int contador = 0;
    static bool listo = false;

    static readonly object cerrojo = new object();

    // error A corregido
    static void ErrorA()
    {
        Thread uno = new Thread(() =>
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Jamaica");
                Thread.Sleep(100);
            }
        });

        Thread dos = new Thread(() =>
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Fiji");
                Thread.Sleep(100);
            }
        });

        uno.Start();
        dos.Start();

        uno.Join();
        dos.Join();
    }

    // error B corregido
    static void ErrorB()
    {
        long suma = 0;

        Thread t = new Thread(() =>
        {
            for (int i = 0; i < 5000000; i++)
            {
                suma++;
            }
        });

        t.Start();

        // esperamos antes de mostrar la suma
        t.Join();

        Console.WriteLine($"Suma: {suma}");
    }

    // error C corregido
    static void ErrorC()
    {
        Thread ret = new Thread(() =>
        {
            lock (cerrojo)
            {
                // comprobamos el saldo cada vez
                while (saldo < 50)
                {
                    Monitor.Wait(cerrojo);
                }

                saldo -= 50;
            }
        });

        Thread ing = new Thread(() =>
        {
            lock (cerrojo)
            {
                saldo += 50;
                Monitor.PulseAll(cerrojo);
            }
        });

        ret.Start();
        ing.Start();

        ret.Join();
        ing.Join();

        Console.WriteLine($"Saldo final: {saldo}");
    }

    // error D corregido
    static void ErrorD()
    {
        Thread t = new Thread(() =>
        {
            lock (cerrojo)
            {
                while (!listo)
                {
                    Monitor.Wait(cerrojo);
                }
            }
        });

        t.Start();

        // avisamos dentro del lock
        lock (cerrojo)
        {
            listo = true;
            Monitor.PulseAll(cerrojo);
        }

        t.Join();

        Console.WriteLine("Aviso correcto");
    }

    // error E corregido
    static void ErrorE()
    {
        Thread[] hilos = new Thread[4];

        for (int i = 0; i < 4; i++)
        {
            hilos[i] = new Thread(() =>
            {
                for (int j = 0; j < 100000; j++)
                {
                    // usamos siempre el mismo cerrojo
                    lock (cerrojo)
                    {
                        contador++;
                    }
                }
            });

            hilos[i].Start();
        }

        foreach (Thread h in hilos)
        {
            h.Join();
        }

        Console.WriteLine($"Contador: {contador}");
    }

    static void Main()
    {
        Console.WriteLine("ERROR A");
        ErrorA();

        Console.WriteLine("\nERROR B");
        ErrorB();

        Console.WriteLine("\nERROR C");
        ErrorC();

        Console.WriteLine("\nERROR D");
        ErrorD();

        Console.WriteLine("\nERROR E");
        ErrorE();

        Console.WriteLine("\nFin del programa");
    }
}
