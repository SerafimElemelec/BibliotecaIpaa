using BibliotecaIpaa.Security;
using BibliotecaIpaa.Services.Auth;
using System.Web.UI;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.UiPermission
{
    public static class UiPermissionEngine
    {
        //public static void AplicarPermissoes(Control container)
        //{
        //    foreach (System.Web.UI.Control c in container.Controls)
        //    {
        //        Botões normais
        //        if (c is Button btn && btn.Tag != null)
        //        {
        //            Aplicar(botão: btn);
        //        }

        //        Se tiver containers dentro(Panel, GroupBox, etc)
        //        if (c.HasChildren)
        //        {
        //            AplicarPermissoes(c);
        //        }
        //    }
        //}

        private static void Aplicar(Button btn)
        {
            var role = SessionManager.UsuarioLogado?.Role;

            string tag = btn.Tag.ToString().ToUpper();

            switch (tag)
            {
                case "CRIAR":
                    btn.Enabled = Permissoes.PodeCriar(role);
                    break;

                case "EDITAR":
                    btn.Enabled = Permissoes.PodeEditar(role);
                    break;

                case "ELIMINAR":
                    btn.Enabled = Permissoes.PodeExcluir(role);
                    break;

                case "VISUALIZAR":
                    btn.Enabled = Permissoes.PodeVisualizar(role);
                    break;
            }
        }
    }
}
