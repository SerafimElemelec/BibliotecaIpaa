using System;

namespace BibliotecaIpaa.Repositorios.DTOs
{
    public class AlunoListaDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string SobreNome { get; set; }
        public string NumeroEstudante { get; set; }
        public string Classe { get; set; }
        public string Periodo { get; set; }
        public string Turma { get; set; }
        public int IdTurma { get; set; }

        public DateTime DataCadastro { get; set; }

        public string NomeCompleto => Nome + " " + SobreNome;
    }
}
