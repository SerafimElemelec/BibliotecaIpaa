using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios;
using System;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.AddDatas
{
    public partial class FormDataUsuario : Form
    {
        private int _usuarioIdSelecionado;
        public FormDataUsuario()
        {
            InitializeComponent();
        }
        private void FormDataUsuario_Load(object sender, EventArgs e)
        {
            TextPerfilUsuario.Items.Add("Admin");
            TextPerfilUsuario.Items.Add("Bibliotecario");
            TextPerfilUsuario.Items.Add("Funcionario");
        }
        private void BtnEncerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private async void BtnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var usuario = new Usuario
                {
                    Nome = TextNome.Text,
                    Username = TextNomeUsuario.Text,
                    Password = TextPassword.Text,
                    Role = TextPerfilUsuario.Text
                };

                var service = new UsuarioService(new UsuarioRepository(new ConnectionFactory()));


                await service.Criar(usuario);

                MessageBox.Show("Usuário criado com sucesso!");

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void BtnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                var usuario = new Usuario
                {
                    Id = _usuarioIdSelecionado,
                    Nome = TextNome.Text,
                    Username = TextNomeUsuario.Text,
                    Password = TextPassword.Text,
                    Role = TextPerfilUsuario.Text
                };

                var service = new UsuarioService(new UsuarioRepository(new ConnectionFactory()));

                await service.Atualizar(usuario);

                MessageBox.Show("Usuário atualizado!");

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void LimparCampos()
        {
            TextNome.Clear();
            TextNomeUsuario.Clear();
            TextPassword.Clear();
            TextPerfilUsuario.SelectedIndex = -1;
        }
    }
}
