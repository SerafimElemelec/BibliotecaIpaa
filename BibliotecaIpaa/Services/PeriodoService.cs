using BibliotecaIpaa.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class PeriodoService : BaseService
{
    private readonly PeriodoRepository _repo;

    public PeriodoService(PeriodoRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Periodo>> Listar()
        => _repo.GetAll();

    // CRIAR
    public async Task<int> Criar(Periodo p)
    {
        if (p == null)
            throw new Exception("Dados do período inválidos.");

        ValidarNome(p.Nome, "Período");

        p.Nome = p.Nome.Trim();

        return await ExecutarComTratamento(() => _repo.Insert(p));
    }

    // ATUALIZAR
    public async Task<bool> Atualizar(Periodo p)
    {
        if (p == null)
            throw new Exception("Dados inválidos.");

        ValidarId(p.Id);
        ValidarNome(p.Nome, "Período");

        p.Nome = p.Nome.Trim();

        return await ExecutarComTratamento(async () =>
        {
            var sucesso = await _repo.Update(p);

            if (!sucesso)
                throw new Exception("Não foi possível atualizar o período.");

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
                throw new Exception("Período não encontrado ou já removido.");

            return true;
        });
    }
}