using System;

namespace Taller.NET
{
    internal class PublicacionVideo : Publicacion
    {
        public string Autor { get; set; }
        public string Contenido { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public string UrlVideo { get; set; }
        public int Duracion { get; set; }
    }
}