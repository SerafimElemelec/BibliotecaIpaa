using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class LivroService : BaseService
{
    private readonly LivroRepository _repo;

    public LivroService(LivroRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<LivroListarDTO>> Listar()
        => await _repo.GetAll();

    // CRIAR
    public async Task<int> Criar(Livro l)
    {
        if (l == null)
            throw new Exception("Dados do livro inválidos.");

        ValidarNome(l.Titulo, "Título");

        if (l.Quantidade <= 0)
            throw new Exception("Quantidade inválida.");

        l.Titulo = l.Titulo.Trim();

        return await ExecutarComTratamento(() => _repo.Insert(l));
    }

    // ATUALIZAR
    public async Task<bool> Atualizar(Livro l)
    {
        if (l == null)
            throw new Exception("Dados inválidos.");

        ValidarId(l.Id);
        ValidarNome(l.Titulo, "Título");

        if (l.Quantidade <= 0)
            throw new Exception("Quantidade inválida.");

        l.Titulo = l.Titulo.Trim();

        return await ExecutarComTratamento(async () =>
        {
            var sucesso = await _repo.Update(l);

            if (!sucesso)
                throw new Exception("Não foi possível atualizar o livro.");

            return true;
        });
    }

    // REMOVER
    public async Task<bool> Remover(int id)
    {
        ValidarId(id);

        return await ExecutarComTratamento(async () =>
        {
            var sucesso = await _repo.Delete(id);

            if (!sucesso)
                throw new Exception("Livro não encontrado ou já removido.");

            return true;
        });
    }
}