using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

public abstract class BaseService
{
    protected async Task<T> ExecutarComTratamento<T>(Func<Task<T>> acao)
    {
        try
        {
            return await acao();
        }
        catch (SqlException ex)
        {
            throw TratarErroSql(ex);
        }
    }

    protected async Task ExecutarComTratamento(Func<Task> acao)
    {
        try
        {
            await acao();
        }
        catch (SqlException ex)
        {
            throw TratarErroSql(ex);
        }
    }

    private Exception TratarErroSql(SqlException ex)
    {
        if (ex.Number == 2627 || ex.Number == 2601)
            return new Exception("Registro duplicado.");

        if (ex.Number == 547)
            return new Exception("Registro está relacionado a outros dados.");

        return new Exception("Erro no banco de dados.");
    }

    protected void ValidarNome(string nome, string campo)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new Exception($"{campo} é obrigatório.");
    }

    protected void ValidarId(int id)
    {
        if (id <= 0)
            throw new Exception("ID inválido.");
    }
}