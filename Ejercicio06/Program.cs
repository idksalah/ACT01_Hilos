
using System;
using System.Threading;

class Cuenta
{
    private int saldo;
    private readonly object cerrojo = new object();

    // constructor de la cuenta
    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    // devolvemos el saldo
    public int Saldo
    {
        get
        {
            lock (cerrojo)
            {
                return saldo;
            }
        }
    }

    // ingresamos dinero
    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;

            Console.WriteLine($"Ingreso: {cantidad} Saldo: {saldo}");

            // avisamos a los hilos que estan esperando
            //Monitor.PulseAll(cerrojo);
        }
    }

    // retiramos dinero
    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            // esperamos si no hay suficiente saldo
            while (saldo < cantidad)
            {
                Console.WriteLine("No hay saldo suficiente, esperando...");
                Monitor.Wait(cerrojo);
            }

            saldo -= cantidad;

            Console.WriteLine($"Retirada: {cantidad} Saldo: {saldo}");
        }
    }
}

class Ej6
{
    static void Main()
    {
        // creamos una cuenta con saldo 0
        Cuenta c = new Cuenta(0);

        // hilo que retira 50 euros
        Thread ret = new Thread(() =>
        {
            c.Retirar(50);
        });

        // hilo que hace 5 ingresos de 10 euros
        Thread ing = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(100);
                c.Ingresar(10);
            }
        });

        // iniciamos los hilos
        ret.Start();
        ing.Start();

        // esperamos a que terminen
        ret.Join();
        ing.Join();

        Console.WriteLine($"Saldo final: {c.Saldo}");
    }
}
