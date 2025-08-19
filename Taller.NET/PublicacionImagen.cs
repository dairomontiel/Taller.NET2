using System;

namespace Taller.NET
{
    internal class PublicacionImagen : Publicacion
    {
        public string Autor { get; set; }
        public string Contenido { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public string UrlImagen { get; set; }
    }
}