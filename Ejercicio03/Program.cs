
using System;
using System.Threading;

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;

    public long Resultado { get; private set; }

    // constructor para guardar los datos y el tramo
    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    // metodo que suma los numeros del tramo
    public void Run()
    {
        for (int i = ini; i < fin; i++)
        {
            Resultado += datos[i];
        }
    }
}

class Ej3
{
    static void Main()
    {
        // creamos un array de 1000 numeros
        int[] datos = new int[1000];

        // rellenamos el array del 1 al 1000
        for (int i = 0; i < datos.Length; i++)
        {
            datos[i] = i + 1;
        }

        // creamos 4 sumadores y 4 hilos
        Sumador[] sumadores = new Sumador[4];
        Thread[] hilos = new Thread[4];

        // repartimos 250 numeros a cada hilo
        for (int i = 0; i < 4; i++)
        {
            sumadores[i] = new Sumador(datos, i * 250, (i + 1) * 250);
            hilos[i] = new Thread(sumadores[i].Run);
            hilos[i].Start();
        }

        // esperamos a que terminen los hilos
        for (int i = 0; i < 4; i++)
        {
            hilos[i].Join();
        }

        long total = 0;

        // sumamos los resultados de cada hilo
        for (int i = 0; i < 4; i++)
        {
            total += sumadores[i].Resultado;
        }

        Console.WriteLine($"Total: {total}");
    }
}
