using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class AlunoService : BaseService
{
    private readonly AlunoRepository _repo;

    //AlunoListaDTO alunoListaDTO = new AlunoListaDTO();

    public AlunoService(AlunoRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<AlunoListaDTO>> Listar()
     => await _repo.GetAll();

    public Task<Aluno> Obter(int id)
        => _repo.GetById(id);

    // CRIAR
    public async Task<int> Criar(Aluno a)
    {
        if (a == null)
            throw new Exception("Dados do aluno inválidos.");

        ValidarNome(a.Nome, "Nome");
        ValidarNome(a.NumeroMatricula, "Matrícula");

        a.Nome = a.Nome.Trim();
        a.NumeroMatricula = a.NumeroMatricula.Trim();

        return await ExecutarComTratamento(() => _repo.Insert(a));
    }

    // ATUALIZAR
    public async Task<bool> Atualizar(Aluno a)
    {
        if (a == null)
            throw new Exception("Dados inválidos.");

        ValidarId(a.Id);
        ValidarNome(a.Nome, "Nome");
        ValidarNome(a.NumeroMatricula, "Matrícula");

        a.Nome = a.Nome.Trim();
        a.NumeroMatricula = a.NumeroMatricula.Trim();

        return await ExecutarComTratamento(async () =>
        {
            var sucesso = await _repo.Update(a);

            if (!sucesso)
                throw new Exception("Não foi possível atualizar o aluno.");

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
                throw new Exception("Aluno não encontrado ou já removido.");

            return true;
        });
    }
}