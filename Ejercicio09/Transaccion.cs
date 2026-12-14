using System;
using System.Collections.Generic;
using System.Text;


namespace Ejercicio09
{
    internal class Transaccion
    {
        public int Origen;
        public int Destino;
        public int Cantidad;

        // constructor para guardar los datos
        public Transaccion(int origen, int destino, int cantidad)
        {
            Origen = origen;
            Destino = destino;
            Cantidad = cantidad;
        }
    }
}
