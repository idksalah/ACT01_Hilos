using System;
using System.Collections.Generic;
using System.Text;



namespace Ejercicio09
{
    internal class Banco
    {
        private CuentaBancaria[] cuentas;
        private readonly object cerrojo = new object();

        private int aplicadas = 0;
        private int rechazadas = 0;

        // constructor del banco
        public Banco()
        {
            // creamos 5 cuentas con 1000 euros cada una
            cuentas = new CuentaBancaria[5];

            for (int i = 0; i < cuentas.Length; i++)
            {
                cuentas[i] = new CuentaBancaria(1000);
            }
        }

        // metodo para realizar transferencias
        public void Transferir(Transaccion t)
        {
            lock (cerrojo)
            {
                // comprobamos si hay suficiente saldo
                if (cuentas[t.Origen].Saldo >= t.Cantidad)
                {
                    cuentas[t.Origen].Reintegro(t.Cantidad);
                    cuentas[t.Destino].Ingreso(t.Cantidad);

                    aplicadas++;
                }
                else
                {
                    // si no hay saldo rechazamos la transferencia
                    rechazadas++;
                }
            }
        }

        // mostramos los resultados finales
        public void MostrarResultados()
        {
            int total = 0;

            for (int i = 0; i < cuentas.Length; i++)
            {
                Console.WriteLine($"Cuenta {i + 1}: {cuentas[i].Saldo} euros");

                total += cuentas[i].Saldo;
            }

            Console.WriteLine($"\nSaldo total: {total}");
            Console.WriteLine($"Transferencias aplicadas: {aplicadas}");
            Console.WriteLine($"Transferencias rechazadas: {rechazadas}");
            Console.WriteLine($"Total transferencias: {aplicadas + rechazadas}");

            // comprobamos que los resultados sean correctos
            Console.WriteLine($"Saldo correcto: {total == 5000}");
            Console.WriteLine($"Transferencias correctas: {aplicadas + rechazadas == 200}");
        }
    }
}
