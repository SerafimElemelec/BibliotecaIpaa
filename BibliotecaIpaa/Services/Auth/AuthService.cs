using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios;
using BibliotecaIpaa.Security;
using System;
using System.Threading.Tasks;

public class AuthService
{
    private readonly UsuarioRepository _repo;

    public AuthService(UsuarioRepository repo)
    {
        _repo = repo;
    }

    public async Task<Usuario> Login(string user, string pass)
    {
        var usuario = await _repo.Login(user, pass);

        if (usuario == null)
            throw new Exception("Login inválido");
       
        // Guarda o usu+ario globalmente
        SessionManager.UsuarioLogado = usuario;

        return usuario;
    }
}