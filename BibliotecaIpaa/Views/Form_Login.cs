using BibliotecaIpaa.Security;
using BibliotecaIpaa.Services;
using System;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views
{
    public partial class Form_Login : Form
    {
        UsuarioService _service = new UsuarioService();
        public Form_Login()
        {
            InitializeComponent();
            label_direitos_autorais.Text = $"IPAA Todos os direitos reservados © {DateTime.Now.Year}";
        }

        private void Form_Login_Load(object sender, EventArgs e)
        {

        }
        // Iniciar sessão
        private async void btn_iniciar_sessao_Click(object sender, EventArgs e)
        {
            try
            {
                var user = await _service.Login(text_telefone_email.Text, text_palavra_passe.Text);

                // GUARDAR NA SESSÃO
                SessionManager.UsuarioLogado = user;

                MessageBox.Show("Bem-vindo " + user.Nome);

                Form_Principal main = new Form_Principal();
                main.Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
