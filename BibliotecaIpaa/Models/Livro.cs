using System.Collections.Generic;

namespace BibliotecaIpaa.Models
{

    public partial class Livro
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public int? AnoPublicacao { get; set; }

        public int? IdCategoria { get; set; }

        public int? Quantidade { get; set; }

        public Categoria Categoria { get; set; }
    }
}