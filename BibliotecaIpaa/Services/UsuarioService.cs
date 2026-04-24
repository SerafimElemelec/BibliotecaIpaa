using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class UsuarioService : BaseService
{
    private readonly UsuarioRepository _repo;

    public UsuarioService()
    {
        _repo = new UsuarioRepository(new ConnectionFactory());
    }

    public Task<IEnumerable<Usuario>> Listar()
        => _repo.GetAll();

    public Task<Usuario> Obter(int id)
        => _repo.GetById(id);

    public async Task<Usuario> Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
            throw new Exception("Preencha todos os campos.");

        var user = await _repo.Login(username, password);

        if (user == null)
            throw new Exception("Credenciais inválidas.");

        return user;
    }

    public async Task<int> Criar(Usuario u)
    {
        if (u == null)
            throw new Exception("Dados inválidos.");

        ValidarNome(u.Nome, "Nome");

        return await ExecutarComTratamento(() => _repo.Insert(u));
    }

    public async Task<bool> Atualizar(Usuario u)
    {
        if (u == null)
            throw new Exception("Dados inválidos.");

        ValidarId(u.Id);
        ValidarNome(u.Nome, "Nome");

        return await ExecutarComTratamento(async () =>
        {
            var ok = await _repo.Update(u);

            if (!ok)
                throw new Exception("Não foi possível atualizar o usuário.");

            return true;
        });
    }

    public async Task<bool> Remover(int id)
    {
        ValidarId(id);

        return await ExecutarComTratamento(async () =>
        {
            var ok = await _repo.Delete(id);

            if (!ok)
                throw new Exception("Usuário não encontrado.");

            return true;
        });
    }
}