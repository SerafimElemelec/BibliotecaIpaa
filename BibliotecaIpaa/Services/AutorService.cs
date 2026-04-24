using BibliotecaIpaa.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class AutorService : BaseService
{
    private readonly AutorRepository _repo;

    public AutorService(AutorRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Autor>> Listar()
        => _repo.GetAll();

    // CRIAR
    public async Task<int> Criar(Autor a)
    {
        if (a == null)
            throw new Exception("Dados do autor inválidos.");

        ValidarNome(a.Nome, "Autor");

        a.Nome = a.Nome.Trim();

        return await ExecutarComTratamento(() => _repo.Insert(a));
    }

    // ATUALIZAR
    public async Task<bool> Atualizar(Autor a)
    {
        if (a == null)
            throw new Exception("Dados inválidos.");

        ValidarId(a.Id);
        ValidarNome(a.Nome, "Autor");

        a.Nome = a.Nome.Trim();

        return await ExecutarComTratamento(async () =>
        {
            var sucesso = await _repo.Update(a);

            if (!sucesso)
                throw new Exception("Não foi possível atualizar o autor.");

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
                throw new Exception("Autor não encontrado ou já removido.");

            return true;
        });
    }
}