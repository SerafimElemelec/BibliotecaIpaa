using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class AutorLivroService : BaseService
{
    private readonly LivroAutorRepository _repo;

    public AutorLivroService(LivroAutorRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<AutorLivroDTO>> Listar()
        => _repo.GetAll();

    // CRIAR RELAÇÃO
    public async Task Criar(AutorLivro al)
    {
        ValidarEntidade(al);

        await ExecutarComTratamento(() =>
            _repo.Insert(al)
        );
    }

    // REMOVER RELAÇÃO
    public async Task Remover(int idLivro, int idAutor)
    {
        ValidarId(idLivro);
        ValidarId(idAutor);

        await ExecutarComTratamento(() =>
            _repo.Delete(idLivro, idAutor)
        );
    }

    // -------------------------
    // VALIDAÇÕES INTERNAS
    // -------------------------

    private void ValidarEntidade(AutorLivro al)
    {
        if (al == null)
            throw new Exception("Dados inválidos.");

        if (al.IdLivro <= 0)
            throw new Exception("Livro inválido.");

        if (al.IdAutor <= 0)
            throw new Exception("Autor inválido.");
    }
}