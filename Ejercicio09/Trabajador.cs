using System;
using System.Collections.Generic;
using System.Text;


namespace Ejercicio09
{
    internal class Trabajador
    {
        private BufferTransacciones buffer;
        private Banco banco;

        // constructor del trabajador
        public Trabajador(BufferTransacciones buffer, Banco banco)
        {
            this.buffer = buffer;
            this.banco = banco;
        }

        public void Run()
        {
            while (true)
            {
                // sacamos una transaccion del buffer
                Transaccion? t = buffer.Extraer();

                // si recibe null termina el hilo
                if (t == null)
                {
                    break;
                }

                // realizamos la transferencia
                banco.Transferir(t);
            }
        }
    }
}

