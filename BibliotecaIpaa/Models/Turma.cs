using System;
using System.Collections.Generic;

namespace BibliotecaIpaa.Models
{
    public partial class Turma
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public int IdClasse { get; set; }

        public int IdPeriodo { get; set; }

        public Classe Classe { get; set; } 
        public Periodo Periodo { get; set; }
    }
}