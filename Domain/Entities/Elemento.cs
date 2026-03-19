namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Entities
{
    public class Elemento
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public bool Activo { get; set; } = true;
        public Categoria? Categoria { get; set; }
    }
}
