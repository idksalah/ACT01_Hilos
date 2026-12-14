using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace Ejercicio09
{
    internal class Lector
    {
        private BufferTransacciones buffer;

        // constructor del lector
        public Lector(BufferTransacciones buffer)
        {
            this.buffer = buffer;
        }

        public void Run()
        {
            Random random = new Random();

            // generamos 200 transferencias
            for (int i = 0; i < 200; i++)
            {
                int origen = random.Next(0, 5);
                int destino = random.Next(0, 5);

                // evitamos que sean la misma cuenta
                while (origen == destino)
                {
                    destino = random.Next(0, 5);
                }

                // generamos una cantidad entre 1 y 600
                int cantidad = random.Next(1, 601);

                Transaccion t = new Transaccion(origen, destino, cantidad);

                // guardamos la transaccion
                buffer.Almacenar(t);
            }

            // enviamos un null para cada trabajador
            for (int i = 0; i < 3; i++)
            {
                buffer.Almacenar(null);
            }
        }
    }
}

