using BibliotecaIpaa.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ClasseService : BaseService
{
    private readonly ClasseRepository _repo;

    public ClasseService(ClasseRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Classe>> Listar()
        => _repo.GetAll();

    // CRIAR
    public async Task<int> Criar(Classe c)
    {
        if (c == null)
            throw new Exception("Dados da classe inválidos.");

        ValidarNome(c.Nome, "Classe");

        c.Nome = c.Nome.Trim();

        return await ExecutarComTratamento(() => _repo.Insert(c));
    }

    // ATUALIZAR
    public async Task<bool> Atualizar(Classe c)
    {
        if (c == null)
            throw new Exception("Dados inválidos.");

        ValidarId(c.Id);
        ValidarNome(c.Nome, "Classe");

        c.Nome = c.Nome.Trim();

        return await ExecutarComTratamento(async () =>
        {
            var sucesso = await _repo.Update(c);

            if (!sucesso)
                throw new Exception("Não foi possível atualizar a classe.");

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
                throw new Exception("Não foi possível remover a classe.");

            return true;
        });
    }
}