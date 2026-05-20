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
            => role == RolePadrao.Admin
            || role == RolePadrao.Bibliotecario;
    }
}
