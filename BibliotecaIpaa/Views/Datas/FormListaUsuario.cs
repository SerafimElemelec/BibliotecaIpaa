using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Repositorios;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.AddDatas
{
    public partial class FormListaUsuario : Form
    {
        // Campo para armazenar o formulário aberto
        private FormDataUsuario formUsuario;

        private UsuarioService _service;

        public FormListaUsuario()
        {
            InitializeComponent();
            _service = new UsuarioService(new UsuarioRepository(new ConnectionFactory()));
        }
        private void FormListaUsuario_Load(object sender, EventArgs e)
        {
            CarregarUsuario();
        }
        public async void CarregarUsuario()
        {
            var dados = await _service.Listar();

            DGV.DataSource = dados;

            DGV.ClearSelection();
            DGV.CurrentCell = null;

            DGV.Columns["Password"].Visible = false;
        }
        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            if (formUsuario == null || formUsuario.IsDisposed)
            {
                formUsuario = new FormDataUsuario();

                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
                int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formUsuario.Height;
                int margemEsquerda = 0;
                formX -= margemEsquerda;
                if (formX < 0)
                {
                    formX = 0;
                }
                if (formX + formUsuario.Width > screenWidth)
                {
                    formX = screenWidth - formUsuario.Width;
                }
                if (formY < 0)
                {
                    formY = 0;
                }
                formUsuario.StartPosition = FormStartPosition.Manual;
                formUsuario.Location = new Point(formX, formY);
                formUsuario.Show();
                formUsuario.FormClosed += (s, args) => { formUsuario = null; };
                formUsuario.FormClosed += formUsuario_FormClosed;
            }
        }
        private void formUsuario_FormClosed(object sender, FormClosedEventArgs e)
        {
            CarregarUsuario();
        }

        private void BtnAtualizar_Click(object sender, EventArgs e)
        {
            if (formUsuario == null || formUsuario.IsDisposed)
            {
                formUsuario = new FormDataUsuario();

                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
                int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formUsuario.Height;
                int margemEsquerda = 0;
                formX -= margemEsquerda;
                if (formX < 0)
                {
                    formX = 0;
                }
                if (formX + formUsuario.Width > screenWidth)
                {
                    formX = screenWidth - formUsuario.Width;
                }
                if (formY < 0)
                {
                    formY = 0;
                }
                formUsuario.StartPosition = FormStartPosition.Manual;
                formUsuario.Location = new Point(formX, formY);
                formUsuario.Show();

                if (DGV.SelectedRows.Count > 0)
                {
                    formUsuario._usuarioIdSelecionado = Convert.ToInt32(DGV.CurrentRow.Cells[0].Value);
                    formUsuario.TextNome.Text = DGV.CurrentRow.Cells[1].Value.ToString();
                    formUsuario.TextNomeUsuario.Text = DGV.CurrentRow.Cells[2].Value.ToString();
                    formUsuario.TextPassword.Text = DGV.CurrentRow.Cells[3].Value.ToString();
                    formUsuario.TextPerfilUsuario.Text = DGV.CurrentRow.Cells[4].Value.ToString();
                  
                    formUsuario.BtnCadastrar.Visible = false;
                    formUsuario.BtnAtualizar.Visible = true;
                    formUsuario.labelnfo.Text = "Atualizar usuário";
                }
                else
                {
                    MessageBox.Show("Selecione o Usuário que pretende atualizar e tente novamente!", "Falha ao atualizar", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }


                formUsuario.FormClosed += (s, args) => { formUsuario = null; };
                formUsuario.FormClosed += formUsuario_FormClosed;
            }
        }

        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGV.CurrentRow == null) return;

                int id = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value);

                var confirm = MessageBox.Show(
                    "Deseja eliminar este usuário?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    var service = new UsuarioService(new UsuarioRepository(new ConnectionFactory()));

                    await service.Remover(id);

                    MessageBox.Show("Usuário eliminado!");

                    CarregarUsuario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
