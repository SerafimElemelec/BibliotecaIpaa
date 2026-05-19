using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class EmprestimoService : BaseService
{
    private readonly EmprestimoRepository _repo;
    private readonly LivroRepository _livroRepo;

    public EmprestimoService(
        EmprestimoRepository repo,
        LivroRepository livroRepo)
    {
        _repo = repo;
        _livroRepo = livroRepo;
    }

    public Task<IEnumerable<EmprestimoDTO>> Listar()
        => _repo.GetAll();

    // CRIAR EMPRÉSTIMO
    public async Task<int> Criar(Emprestimo e)
    {
        if (e == null)
            throw new Exception("Dados do empréstimo inválidos.");

        ValidarId(e.IdLivro);

        return await ExecutarComTratamento(async () =>
        {
            var livro = await _livroRepo.GetById(e.IdLivro);

            if (livro == null)
                throw new Exception("Livro não encontrado.");

            if (livro.Quantidade <= 0)
                throw new Exception("Sem stock de livros.");

            // Atualiza stock
            livro.Quantidade -= 1;
            await _livroRepo.Update(livro);

            // Define data de empréstimo
            e.DataEmprestimo = DateTime.Now;

            return await _repo.Insert(e);
        });
    }

    // DEVOLVER LIVRO
    public async Task<bool> Devolver(Emprestimo e)
    {
        if (e == null)
            throw new Exception("Dados inválidos.");

        ValidarId(e.Id);
        ValidarId(e.IdLivro);

        return await ExecutarComTratamento(async () =>
        {
            var livro = await _livroRepo.GetById(e.IdLivro);

            if (livro == null)
                throw new Exception("Livro não encontrado.");

            // Atualiza devolução
            e.DataDevolucao = DateTime.Now;

            // Atualiza stock
            livro.Quantidade += 1;
            await _livroRepo.Update(livro);

            var sucesso = await _repo.Update(e);

            if (!sucesso)
                throw new Exception("Não foi possível registar a devolução.");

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
                throw new Exception("Emprétimo não encontrado ou já removido.");

            return true;
        });
}
}