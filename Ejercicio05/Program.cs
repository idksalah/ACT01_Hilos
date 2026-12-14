
using System;
using System.Threading;

class ContadorLock
{
    public int Valor;
    private readonly object cerrojo = new object();

    // incrementamos usando lock
    public void Incrementar()
    {
        lock (cerrojo)
        {
            Valor++;
        }
    }
}

class ContadorInterlocked
{
    public int Valor;

    // incrementamos usando interlocked
    public void Incrementar()
    {
        Interlocked.Increment(ref Valor);
    }
}

class Ej5
{
    const int HILOS = 4;
    const int VUELTAS = 100000;

    static void Main()
    {
        // creamos los dos contadores
        ContadorLock c1 = new ContadorLock();
        ContadorInterlocked c2 = new ContadorInterlocked();

        Thread[] t = new Thread[HILOS];

        // prueba con lock
        for (int i = 0; i < HILOS; i++)
        {
            t[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                {
                    c1.Incrementar();
                }
            });

            t[i].Start();
        }

        foreach (Thread h in t)
        {
            h.Join();
        }

        Console.WriteLine($"Con lock: {c1.Valor}");

        // prueba con interlocked
        for (int i = 0; i < HILOS; i++)
        {
            t[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                {
                    c2.Incrementar();
                }
            });

            t[i].Start();
        }

        foreach (Thread h in t)
        {
            h.Join();
        }

        Console.WriteLine($"Con Interlocked: {c2.Valor}");
        Console.WriteLine("Esperado: 400000");
    }
}
