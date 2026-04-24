using BibliotecaIpaa.Models;

namespace BibliotecaIpaa.Security
{
    public static class SessionManager
    {
        public static Usuario UsuarioLogado { get; set; }

        public static bool IsAdmin()
            => UsuarioLogado?.Role == "Admin";

        public static bool IsBibliotecario()
            => UsuarioLogado?.Role == "Bibliotecario";
    }
}
