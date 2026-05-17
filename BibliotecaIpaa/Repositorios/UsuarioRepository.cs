using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BibliotecaIpaa.Repositorios
{
    public class UsuarioRepository : BaseRepository
    {
        public UsuarioRepository(ConnectionFactory factory) : base(factory) { }

        // LOGIN
        public async Task<Usuario> Login(string username, string password)
        {
            return await QueryFirstAsync<Usuario>(
                "SELECT * FROM Usuario WHERE Username = @Username AND Password = @Password",
                new { Username = username, Password = password });
        }

        // LISTAR
        public Task<IEnumerable<Usuario>> GetAll()
            => QueryAsync<Usuario>("SELECT * FROM Usuario;");

        // OBTER POR ID
        public Task<Usuario> GetById(int id)
            => QueryFirstAsync<Usuario>(
                "SELECT * FROM Usuario WHERE Id = @Id",
                new { Id = id });

        // INSERIR
        public Task<int> Insert(Usuario u)
        {
            string sql = @"
                INSERT INTO Usuario (Nome, Username, Password, Role)
                VALUES (@Nome, @Username, @Password, @Role);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            return ExecuteScalarAsync(sql, u);
        }

        // ATUALIZAR
        public Task<bool> Update(Usuario u)
        {
            string sql = @"
                UPDATE Usuario
                SET Nome = @Nome,
                    Username = @Username,
                    Password = @Password,
                    Role = @Role
                WHERE Id = @Id";

            return ExecuteAsync(sql, u)
                .ContinueWith(t => t.Result > 0);
        }

        // DELETE
        public Task<bool> Delete(int id)
        {
            return ExecuteAsync(
                "DELETE FROM Usuario WHERE Id = @Id",
                new { Id = id }
            ).ContinueWith(t => t.Result > 0);
        }
    }
}