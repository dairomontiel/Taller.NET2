using System;

namespace Taller.NET
{
    internal class CuentaBancaria
    {
        public string Titular { get; internal set; }
        public string NumeroCuenta { get; internal set; }

        internal void Depositar(int v)
        {
            throw new NotImplementedException();
        }

        internal void MostrarSaldo()
        {
            throw new NotImplementedException();
        }

        internal void Retirar(int v)
        {
            throw new NotImplementedException();
        }
    }
}