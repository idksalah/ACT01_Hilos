
using System;
using System.Threading;

namespace Ejercicio09
{
    internal class Program
    {
        static void Main()
        {
            // creamos el banco y el buffer de 10 posiciones
            Banco banco = new Banco();
            BufferTransacciones buffer = new BufferTransacciones(10);

            // creamos el hilo lector
            Lector lector = new Lector(buffer);
            Thread hiloLector = new Thread(lector.Run);

            // creamos los 3 hilos trabajadores
            Thread[] hilos = new Thread[3];

            for (int i = 0; i < hilos.Length; i++)
            {
                Trabajador trabajador = new Trabajador(buffer, banco);

                hilos[i] = new Thread(trabajador.Run);
            }

            Console.WriteLine("TRANSACCIONES BANCARIAS");
            Console.WriteLine("-----------------------");

            // iniciamos el lector
            hiloLector.Start();

            // iniciamos los trabajadores
            foreach (Thread h in hilos)
            {
                h.Start();
            }

            // esperamos a que termine el lector
            hiloLector.Join();

            // esperamos a que terminen los trabajadores
            foreach (Thread h in hilos)
            {
                h.Join();
            }

            // mostramos los resultados finales
            banco.MostrarResultados();

            Console.WriteLine("\nFin del programa");
        }
    }
}
