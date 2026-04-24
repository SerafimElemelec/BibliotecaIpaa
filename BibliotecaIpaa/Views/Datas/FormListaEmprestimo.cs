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
                if (DGV.SelectedRows.Count > 0)
                {
                    var emprestimo = new Emprestimo
                    {
                        Id = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value),
                        IdAluno = Convert.ToInt32(DGV.CurrentRow.Cells["IdAluno"].Value),
                        IdLivro = Convert.ToInt32(DGV.CurrentRow.Cells["IdLivro"].Value),
                        DataEmprestimo = Convert.ToDateTime(DGV.CurrentRow.Cells["DataEmprestimo"].Value),
                        DataPrevista = Convert.ToDateTime(DGV.CurrentRow.Cells["DataPrevista"].Value),
                        Estado = DGV.CurrentRow.Cells["Estado"].Value.ToString()
                    };
                    formEmprestimos.BtnCadastrar.Visible = false;
                    formEmprestimos.BtnAtualizar.Visible = true;
                    formEmprestimos.labelInfo.Text = "Atualizar empréstimo";
                }
                else
                {
                    MessageBox.Show("Selecione o Empréstimo que pretende atualizar e tente novamente!", "Falha ao atualizar", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }

                formEmprestimos.FormClosed += (s, args) => { formEmprestimos = null; };
                formEmprestimos.FormClosed += FormEmprestimos_FormClosed;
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
