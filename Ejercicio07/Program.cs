
using System;
using System.Threading;

class Cola
{
    private readonly int[] datos;
    private int sigEnt, sigSal, ocupados;
    private readonly object cerrojo = new object();

    // constructor para crear la cola
    public Cola(int tam)
    {
        datos = new int[tam];
    }

    // metodo para guardar un numero
    public void Almacenar(int x)
    {
        lock (cerrojo)
        {
            // si la cola esta llena esperamos
            while (ocupados == datos.Length)
            {
                Monitor.Wait(cerrojo);
            }

            datos[sigEnt] = x;

            // avanzamos a la siguiente posicion
            sigEnt = (sigEnt + 1) % datos.Length;

            ocupados++;

            // avisamos a los consumidores
            Monitor.PulseAll(cerrojo);
        }
    }

    // metodo para sacar un numero
    public int Extraer()
    {
        lock (cerrojo)
        {
            // si la cola esta vacia esperamos
            while (ocupados == 0)
            {
                Monitor.Wait(cerrojo);
            }

            int x = datos[sigSal];

            // avanzamos a la siguiente posicion
            sigSal = (sigSal + 1) % datos.Length;

            ocupados--;

            // avisamos de que hay espacio libre
            Monitor.PulseAll(cerrojo);

            return x;
        }
    }
}

class Ej7
{
    static void Main()
    {
        // creamos una cola de 3 posiciones
        Cola buffer = new Cola(3);

        long[] suma = new long[2];

        // hilo productor que genera 20 numeros
        Thread prod = new Thread(() =>
        {
            for (int v = 0; v < 20; v++)
            {
                buffer.Almacenar(v);
            }
        });

        // creamos los dos consumidores
        Thread[] cons = new Thread[2];

        for (int k = 0; k < 2; k++)
        {
            int id = k;

            cons[k] = new Thread(() =>
            {
                // cada consumidor recoge 10 numeros
                for (int n = 0; n < 10; n++)
                {
                    suma[id] += buffer.Extraer();
                }
            });
        }

        // iniciamos el productor
        prod.Start();

        // iniciamos los consumidores
        foreach (Thread c in cons)
        {
            c.Start();
        }

        // esperamos a que terminen
        prod.Join();

        foreach (Thread c in cons)
        {
            c.Join();
        }

        // mostramos los resultados
        Console.WriteLine($"Consumidor 0: {suma[0]}");
        Console.WriteLine($"Consumidor 1: {suma[1]}");
        Console.WriteLine($"Total: {suma[0] + suma[1]}");
    }
}
