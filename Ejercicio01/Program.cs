
using System;
using System.Threading;

class Saludo
{
    private readonly string nombre;

    // constructor para guardar el nombre
    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }

    // metodo que muestra los numeros del 1 al 3
    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");

            // esperamos 100 milisegundos
            Thread.Sleep(100);
        }
    }
}

class Ej1
{
    static void Main()
    {
        // creamos los dos objetos
        Saludo a = new Saludo("Blaise");
        Saludo b = new Saludo("Abdukarim");

        // creamos los dos hilos
        Thread hilo1 = new Thread(a.Run);
        Thread hilo2 = new Thread(b.Run);

        // iniciamos los hilos
        hilo1.Start();
        hilo2.Start();

        // esperamos a que terminen los dos hilos
        hilo1.Join();
        hilo2.Join();

        Console.WriteLine("Fin de Main");
    }
}
