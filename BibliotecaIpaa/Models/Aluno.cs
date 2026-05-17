using System;
using System.Collections.Generic;

namespace BibliotecaIpaa.Models
{

    public partial class Aluno : Emprestimo
    {
        public int Id { get; set; }

        public string Nome { get; set; }
        public string Sobrenome { get; set; }

        public string NumeroMatricula { get; set; }

        public int IdTurma { get; set; }

        public DateTime? DataCadastro { get; set; }

        public Turma Turma { get; set; }

        public string NomeCompleto
        {
            get
            {
                return $"{Nome} {Sobrenome}";
            }
        }
        public string NomeTurma => Turma?.Nome;
        public string NomeClasse => Turma?.Classe?.Nome;
        public string NomePeriodo => Turma?.Periodo?.Nome;
    }

}