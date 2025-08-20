using System;

namespace ProyectoRaiz.Models
{
    public class Planta
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string NombreCientifico { get; set; }
        public string Descripcion { get; set; }
        public int CategoriaId { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Imagen { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public string CategoriaNombre { get; set; }
    }
}