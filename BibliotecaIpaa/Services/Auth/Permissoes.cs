using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;


namespace BibliotecaIpaa.Services.Auth
{
    public static class Permissoes
        {
            public static bool PodeCriar(string role)
                => role == RolePadrao.Admin;

            public static bool PodeEditar(string role)
                => role == RolePadrao.Admin;

            public static bool PodeExcluir(string role)
                => role == RolePadrao.Admin;

            public static bool PodeVisualizar(string role)
                => role == RolePadrao.Admin || role == RolePadrao.Funcionario;
    }
}
