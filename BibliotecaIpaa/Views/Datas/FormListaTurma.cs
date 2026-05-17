using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Views.AddDatas;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormListaTurma : Form
    {
        // Campo para armazenar o formulário aberto
        private FormDataTurma formTurma;

        private TurmaService _service;
        public FormListaTurma()
        {
            InitializeComponent();

            _service = new TurmaService(new TurmaRepository(new ConnectionFactory()));

            CarregarTurma();
        }
        public async void CarregarTurma()
        {
            var dados = await _service.Listar();

            DGV.DataSource = dados;

            DGV.ClearSelection();
            DGV.CurrentCell = null;


            DGV.Columns["IdClasse"].Visible = false;
            DGV.Columns["IdPeriodo"].Visible = false;
        }
        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            if (formTurma == null || formTurma.IsDisposed)
            {
                formTurma = new FormDataTurma();

                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
                int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formTurma.Height;
                int margemEsquerda = 0;
                formX -= margemEsquerda;
                if (formX < 0)
                {
                    formX = 0;
                }
                if (formX + formTurma.Width > screenWidth)
                {
                    formX = screenWidth - formTurma.Width;
                }
                if (formY < 0)
                {
                    formY = 0;
                }
                formTurma.StartPosition = FormStartPosition.Manual;
                formTurma.Location = new Point(formX, formY);
                formTurma.Show();
                formTurma.FormClosed += (s, args) => { formTurma = null; };
                formTurma.FormClosed += FormTurma_FormClosed;
            }

        }

        private void FormTurma_FormClosed(object sender, FormClosedEventArgs e)
        {
            CarregarTurma();
        }

        private void BtnAtualizar_Click(object sender, EventArgs e)
        {
            if (formTurma == null || formTurma.IsDisposed)
            {
                formTurma = new FormDataTurma();

                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
                int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formTurma.Height;
                int margemEsquerda = 0;
                formX -= margemEsquerda;
                if (formX < 0)
                {
                    formX = 0;
                }
                if (formX + formTurma.Width > screenWidth)
                {
                    formX = screenWidth - formTurma.Width;
                }
                if (formY < 0)
                {
                    formY = 0;
                }
                formTurma.StartPosition = FormStartPosition.Manual;
                formTurma.Location = new Point(formX, formY);


                if (DGV.SelectedRows.Count > 0)
                {
                    formTurma._turmaIdSelecionada = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value);
                    formTurma.TextTurma.Text = DGV.CurrentRow.Cells["Nome"].Value.ToString();

                    formTurma.IdClasseSelecionada = Convert.ToInt32(DGV.CurrentRow.Cells["IdClasse"].Value);

                    formTurma.IdPeriodoSelecionado = Convert.ToInt32(DGV.CurrentRow.Cells["IdPeriodo"].Value);


                    formTurma.BtnCadastrar.Visible = false;
                    formTurma.BtnAtualizar.Visible = true;
                    formTurma.labelnfo.Text = "Atualizar turma";
                }
                else
                {
                    MessageBox.Show("Selecione a Turma que pretende atualizar e tente novamente!", "Falha ao atualizar", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }
                formTurma.FormClosed += (s, args) => { formTurma = null; };
                formTurma.FormClosed += FormTurma_FormClosed;

                formTurma.Show();
            }
        }

        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGV.CurrentRow == null) return;

                int id = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value);

                var confirm = MessageBox.Show(
                    "Deseja eliminar esta turma?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    var service = new TurmaService(new TurmaRepository(new ConnectionFactory()));

                    await service.Remover(id);

                    MessageBox.Show("Turma eliminado!");

                    CarregarTurma();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
    }
}
