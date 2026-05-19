namespace BibliotecaIpaa.Repositorios.DTOs
{
    public class LivroListarDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int? AnoPublicacao { get; set; }
        public string Categoria { get; set; } // Nome da categoria
        public int IdCategoria { get; set; } // Id
        public int? Quantidade { get; set; }

    }
}
