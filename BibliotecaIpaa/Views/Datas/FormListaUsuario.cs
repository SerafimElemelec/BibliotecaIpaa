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
            CarregarAluno();

           
        }
        public async void CarregarAluno()
        {
            var dados = await _service.Listar();

            DGV.DataSource = dados;

            DGV.ClearSelection();
            DGV.CurrentCell = null;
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
            CarregarAluno();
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
                    formUsuario.labelId.Text = DGV.CurrentRow.Cells[0].Value.ToString();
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

        private void BtnEliminar_Click(object sender, EventArgs e)
        {

        }

      
    }
}
