using System;

namespace Taller.NET
{
    internal class Persona
    {
        public string Nombre { get; internal set; }
        public int Edad { get; internal set; }
        public string Documento { get; internal set; }

        internal object EsMayorDeEdad()
        {
            throw new NotImplementedException();
        }

        internal void MostrarDatos()
        {
            throw new NotImplementedException();
        }
    }
}