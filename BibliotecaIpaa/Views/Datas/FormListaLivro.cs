using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Views.AddDatas;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormListaLivro : Form
    {
        // Campo para armazenar o formulário aberto
        private FormDataLivro formLivro;
        private LivroService _service;
        public FormListaLivro()
        {
            InitializeComponent();

            _service = new LivroService(new LivroRepository(new ConnectionFactory()));

            CarregarLivro();
        }
        public async void CarregarLivro()
        {
            var dados = await _service.Listar();

            DGV.DataSource = dados;

            DGV.ClearSelection();
            DGV.CurrentCell = null;

            DGV.Columns["IdCategoria"].Visible = false;
        }

        private void BtnCadastrar_Click(object sender, System.EventArgs e)
        {
            if (formLivro == null || formLivro.IsDisposed)
            {
                formLivro = new FormDataLivro();

                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
                int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formLivro.Height;
                int margemEsquerda = 0;
                formX -= margemEsquerda;
                if (formX < 0)
                {
                    formX = 0;
                }
                if (formX + formLivro.Width > screenWidth)
                {
                    formX = screenWidth - formLivro.Width;
                }
                if (formY < 0)
                {
                    formY = 0;
                }
                formLivro.StartPosition = FormStartPosition.Manual;
                formLivro.Location = new Point(formX, formY);
                formLivro.Show();
                formLivro.FormClosed += (s, args) => { formLivro = null; };
                formLivro.FormClosed += FormLivro_FormClosed;
            }
        }
        private void FormLivro_FormClosed(object sender, FormClosedEventArgs e)
        {
            CarregarLivro();
        }
        private void BtnAtualizar_Click(object sender, EventArgs e)
        {
            if (formLivro == null || formLivro.IsDisposed)
            {
                formLivro = new FormDataLivro();

                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
                int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formLivro.Height;
                int margemEsquerda = 0;
                formX -= margemEsquerda;
                if (formX < 0)
                {
                    formX = 0;
                }
                if (formX + formLivro.Width > screenWidth)
                {
                    formX = screenWidth - formLivro.Width;
                }
                if (formY < 0)
                {
                    formY = 0;
                }
                formLivro.StartPosition = FormStartPosition.Manual;
                formLivro.Location = new Point(formX, formY);

                if (DGV.SelectedRows.Count > 0)
                {
                    formLivro.LivroId = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value);
                    formLivro.TextTitulo.Text = DGV.CurrentRow.Cells["Titulo"].Value.ToString();
                    formLivro.TextAnoPublicacao.Text = DGV.CurrentRow.Cells["AnoPublicacao"].Value.ToString();

                    formLivro.IdCategoriaSelecionada = Convert.ToInt32(DGV.CurrentRow.Cells["IdCategoria"].Value);
              
                    formLivro.TextQuantidade.Text = DGV.CurrentRow.Cells["Quantidade"].Value.ToString();

                    formLivro.BtnCadastrar.Visible = false;
                    formLivro.BtnAtualizar.Visible = true;
                    formLivro.labelInfo.Text = "Atualizar livro";
                }
                else
                {
                    MessageBox.Show("Selecione o Livro que pretende atualizar e tente novamente!", "Falha ao atualizar", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }

                formLivro.FormClosed += (s, args) => { formLivro = null; };
                formLivro.FormClosed += FormLivro_FormClosed;
                formLivro.Show();
            }
        }
        private async void BtnEliminar_Click(object sender, System.EventArgs e)
        {
            try
            {
                if (DGV.CurrentRow == null) return;

                int id = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value);

                var confirm = MessageBox.Show(
                    "Deseja eliminar este livro?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    var service = new LivroService(new LivroRepository(new ConnectionFactory()));

                    await service.Remover(id);

                    MessageBox.Show("Livro eliminado!");

                    CarregarLivro();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

      
    }
}
