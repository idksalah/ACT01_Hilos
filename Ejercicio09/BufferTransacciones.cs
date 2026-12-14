using System;
using System.Collections.Generic;
using System.Text;


using System.Threading;

namespace Ejercicio09
{
    internal class BufferTransacciones
    {
        private readonly Transaccion?[] datos;
        private int sigEnt, sigSal, ocupados;
        private readonly object cerrojo = new object();

        // constructor para crear el buffer
        public BufferTransacciones(int tam)
        {
            datos = new Transaccion?[tam];
        }

        // guardamos una transaccion
        public void Almacenar(Transaccion? t)
        {
            lock (cerrojo)
            {
                // si esta lleno esperamos
                while (ocupados == datos.Length)
                {
                    Monitor.Wait(cerrojo);
                }

                datos[sigEnt] = t;

                // pasamos a la siguiente posicion
                sigEnt = (sigEnt + 1) % datos.Length;

                ocupados++;

                // avisamos a los trabajadores
                Monitor.PulseAll(cerrojo);
            }
        }

        // sacamos una transaccion
        public Transaccion? Extraer()
        {
            lock (cerrojo)
            {
                // si esta vacio esperamos
                while (ocupados == 0)
                {
                    Monitor.Wait(cerrojo);
                }

                Transaccion? t = datos[sigSal];

                sigSal = (sigSal + 1) % datos.Length;

                ocupados--;

                // avisamos de que hay espacio libre
                Monitor.PulseAll(cerrojo);

                return t;
            }
        }
    }
}

