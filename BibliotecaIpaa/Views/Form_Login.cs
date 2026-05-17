using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Repositorios;
using BibliotecaIpaa.Security;
using BibliotecaIpaa.Services;
using System;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views
{
    public partial class Form_Login : Form
    {
        //private readonly AuthService _service;
        //private readonly UsuarioService _NovoService;
        public Form_Login()
        {
            InitializeComponent();
            label_direitos_autorais.Text = $"IPAA - Todos os direitos reservados © {DateTime.Now.Year}";
        }

        private void Form_Login_Load(object sender, EventArgs e)
        {

        }
        // Iniciar sessão

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var authService = new AuthService(
                    new UsuarioRepository(new ConnectionFactory())
                );

                var usuario = await authService.Login(
                    text_telefone_email.Text,
                    text_palavra_passe.Text
                );

                // Guardar sessão
                SessionManager.UsuarioLogado = usuario;

                MessageBox.Show("Bem-vindo " + usuario.Nome);

                Form_Principal main = new Form_Principal();
                main.Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ATENÇÃO: ❌\nGeralmente, esta mensagem ao fazer o 'Login', aparece quando o servidor MySQL encontra-se indisponível🔐 ou desligado🔐.\n\nSOLUÇÃO: ✅ \n\nVerifique o estado do seu servidor.\n\nSe o servidor estiver desligado, Ligue-o; Encerra o Sistema. Depois disso, inicializa-o e tente novamente.\n\nSe mesmo ligado o problema persistir🥲 , então, entre em contacto 📞 com o Administrador do sistema.", ex.Message);
            }
        }
    }
}
