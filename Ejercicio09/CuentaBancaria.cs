using System;
using System.Collections.Generic;
using System.Text;


namespace Ejercicio09
{
    internal class CuentaBancaria
    {
        public int Saldo { get; private set; }

        // constructor para guardar el saldo inicial
        public CuentaBancaria(int saldo)
        {
            Saldo = saldo;
        }

        // ingresamos dinero en la cuenta
        public void Ingreso(int cantidad)
        {
            Saldo += cantidad;
        }

        // retiramos dinero de la cuenta
        public void Reintegro(int cantidad)
        {
            Saldo -= cantidad;
        }
    }
}
