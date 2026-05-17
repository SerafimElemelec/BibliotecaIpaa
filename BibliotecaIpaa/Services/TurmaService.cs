using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class TurmaService : BaseService
{
    private readonly TurmaRepository _repo;

    public TurmaService(TurmaRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<TurmaListaDTO>> Listar()
        => _repo.GetAll1();

    // CRIAR
    public async Task<int> Criar(Turma t)
    {
        if (t == null)
            throw new Exception("Dados da turma inválidos.");

        ValidarNome(t.Nome, "Nome da turma");

        t.Nome = t.Nome.Trim();

        return await ExecutarComTratamento(() => _repo.Insert(t));
    }

    // ATUALIZAR
    public async Task<bool> Atualizar(Turma t)
    {
        if (t == null)
            throw new Exception("Dados inválidos.");

        ValidarId(t.Id);
        ValidarNome(t.Nome, "Nome da turma");

        t.Nome = t.Nome.Trim();

        return await ExecutarComTratamento(async () =>
        {
            var sucesso = await _repo.Update(t);

            if (!sucesso)
                throw new Exception("Não foi possível atualizar a turma.");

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
                throw new Exception("Turma não encontrada ou já removida.");

            return true;
        });
    }
}