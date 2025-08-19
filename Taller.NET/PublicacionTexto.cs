using System;

namespace Taller.NET
{
    internal class PublicacionTexto : Publicacion
    {
        public string Autor { get; set; }
        public string Contenido { get; set; }
        public DateTime FechaPublicacion { get; set; }
    }
}