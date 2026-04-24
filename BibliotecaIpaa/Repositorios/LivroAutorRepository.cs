using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public class LivroAutorRepository : BaseRepository
{
    public LivroAutorRepository(ConnectionFactory factory) : base(factory) { }

    public Task<IEnumerable<AutorLivro>> GetAll()
        => QueryAsync<AutorLivro>(@"
            SELECT IdLivro, IdAutor 
            FROM AutorLivro
        ");

    public Task<int> Insert(AutorLivro al)
        => ExecuteScalarAsync(@"
            INSERT INTO AutorLivro (IdLivro, IdAutor)
            VALUES (@IdLivro, @IdAutor)
        ", al);

    public Task<int> Delete(int idLivro, int idAutor)
         => ExecuteAsync(@"
            DELETE FROM AutorLivro 
            WHERE IdLivro = @IdLivro AND IdAutor = @IdAutor
        ", new { IdLivro = idLivro, IdAutor = idAutor });

}