using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using BibliotecaIpaa.Views.AddDatas;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormListaEmprestimo : Form
    {

        // Campo para armazenar o formulário aberto
        private FormDataDevolucao formDataDevolucoes;
        private FormDataEmprestimo formEmprestimos;
        public FormListaEmprestimo()
        {
            InitializeComponent();
        }
        private void FormListaEmprestimo_Load(object sender, EventArgs e)
        {
            CarregarEmprestimos();
        }
        public async void CarregarEmprestimos()
        {
            var service = new EmprestimoService(
                new EmprestimoRepository(new ConnectionFactory()),
                new LivroRepository(new ConnectionFactory())
            );

            var lista = await service.Listar();

            DGV.DataSource = lista.ToList();
            DGV.ClearSelection();

            DGV.Columns["IdAluno"].Visible = false;
            DGV.Columns["IdLivro"].Visible = false;

        }

        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            if (formEmprestimos == null || formEmprestimos.IsDisposed)
            {
                formEmprestimos = new FormDataEmprestimo();

                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
                int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formEmprestimos.Height;
                int margemEsquerda = 0;
                formX -= margemEsquerda;
                if (formX < 0)
                {
                    formX = 0;
                }
                if (formX + formEmprestimos.Width > screenWidth)
                {
                    formX = screenWidth - formEmprestimos.Width;
                }
                if (formY < 0)
                {
                    formY = 0;
                }
                formEmprestimos.StartPosition = FormStartPosition.Manual;
                formEmprestimos.Location = new Point(formX, formY);
                formEmprestimos.Show();
                formEmprestimos.FormClosed += (s, args) => { formEmprestimos = null; };
                formEmprestimos.FormClosed += FormEmprestimos_FormClosed; ;
            }
        }

        private void FormEmprestimos_FormClosed(object sender, FormClosedEventArgs e)
        {
            CarregarEmprestimos();
        }

        private void BtnAtualizar_Click(object sender, EventArgs e)
        {
            if (DGV.CurrentRow == null || DGV.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecione um empréstimo para devolver.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (formDataDevolucoes == null || formDataDevolucoes.IsDisposed)
            {
                formDataDevolucoes = new FormDataDevolucao();

                // posição baseada no form correto
                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;

                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formDataDevolucoes.Height;

                if (formX < 0) formX = 0;
                if (formX + formDataDevolucoes.Width > screenWidth)
                    formX = screenWidth - formDataDevolucoes.Width;
                if (formY < 0) formY = 0;

                formDataDevolucoes.StartPosition = FormStartPosition.Manual;
                formDataDevolucoes.Location = new Point(formX, formY);

                if (DGV.SelectedRows.Count > 0)
                {
                    var row = DGV.CurrentRow;

                    formDataDevolucoes.labeId.Text = row.Cells["Id"].Value.ToString();

                    formDataDevolucoes._IdLivro = Convert.ToInt32(row.Cells["IdLivro"].Value); // 🔥 ESSENCIAL
                    // 🔥 DATA DEVOLUÇÃO (NULL SAFE)
                    formDataDevolucoes.TextDataDevolucao.Text =
                        row.Cells["DataDevolucao"].Value != DBNull.Value &&
                        row.Cells["DataDevolucao"].Value != null
                        ? row.Cells["DataDevolucao"].Value.ToString()
                        : "";

                    // 🔥 ESTADO (NULL SAFE)
                    formDataDevolucoes.TextEstado.Text =
                        row.Cells["Estado"].Value != DBNull.Value &&
                        row.Cells["Estado"].Value != null
                        ? row.Cells["Estado"].Value.ToString()
                        : "";
                }
                else
                {
                    MessageBox.Show("Selecione o Livro que pretende atualizar e tente novamente!", "Falha ao atualizar", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }
               

                formDataDevolucoes.FormClosed += (s, args) => { formDataDevolucoes = null; };
                formDataDevolucoes.FormClosed += FormEmprestimos_FormClosed;

                formDataDevolucoes.Show();
            }
        }
        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGV.CurrentRow == null) return;

                int id = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value);

                var confirm = MessageBox.Show(
                    "Eliminar empréstimo?",
                    "Confirmação",
                    MessageBoxButtons.YesNo);

                if (confirm == DialogResult.Yes)
                {
                    var service = new EmprestimoService(
                        new EmprestimoRepository(new ConnectionFactory()),
                        new LivroRepository(new ConnectionFactory())
                    );

                    await service.Remover(id);

                    CarregarEmprestimos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DGV_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
