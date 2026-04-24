using BibliotecaIpaa.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaIpaa.Repositorios.Interfaces
{
    public interface IAlunoRepository
    {
        Task<IEnumerable<Aluno>> ObterTodos();
        Task<Aluno> ObterPorId(int id);
        Task<int> Inserir(Aluno aluno);
        Task<bool> Atualizar(Aluno aluno);
        Task<bool> Excluir(int id);
    }
}
