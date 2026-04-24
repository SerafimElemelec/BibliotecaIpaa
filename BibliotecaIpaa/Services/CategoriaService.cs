using BibliotecaIpaa.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CategoriaService : BaseService
{
    private readonly CategoriaRepository _repo;

    public CategoriaService(CategoriaRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Categoria>> Listar()
        => _repo.GetAll();

    // CRIAR
    public async Task<int> Criar(Categoria c)
    {
        if (c == null)
            throw new Exception("Dados da categoria inválidos.");

        ValidarNome(c.Nome, "Categoria");

        c.Nome = c.Nome.Trim();

        return await ExecutarComTratamento(() => _repo.Insert(c));
    }

    // ATUALIZAR
    public async Task<bool> Atualizar(Categoria c)
    {
        if (c == null)
            throw new Exception("Dados inválidos.");

        ValidarId(c.Id);
        ValidarNome(c.Nome, "Categoria");

        c.Nome = c.Nome.Trim();

        return await ExecutarComTratamento(async () =>
        {
            var sucesso = await _repo.Update(c);

            if (!sucesso)
                throw new Exception("Não foi possível atualizar a categoria.");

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
                throw new Exception("Categoria não encontrada ou já removida.");

            return true;
        });
    }
}