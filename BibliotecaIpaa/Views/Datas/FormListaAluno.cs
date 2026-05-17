using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Views.AddDatas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormListaAluno : Form
    {
        // Campo para armazenar o formulário aberto
        private FormDataAluno formAluno;
        private AlunoService _service;
        public FormListaAluno()
        {
            InitializeComponent();
            _service = new AlunoService(new AlunoRepository(new ConnectionFactory()));
           
            CarregarAluno();

            //DGV.Columns["Id"].Visible = false;
            //DGV.Columns["IdTurma"].Visible = false;


            //DGV.Columns["NomeTurma"].HeaderText = "Turma";
            //DGV.Columns["NomeClasse"].HeaderText = "Classe";
            //DGV.Columns["NomePeriodo"].HeaderText = "Período";
        }
        public async void CarregarAluno()
        {
            var dados = await _service.Listar();

            DGV.DataSource = dados;

            DGV.ClearSelection();
            DGV.CurrentCell = null;

            string[] ocultar = { "Classe", "Periodo", "IdTurma" };

            foreach (var col in ocultar)
            {
                if (DGV.Columns.Contains(col))
                    DGV.Columns[col].Visible = false;
            }
        }
        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            if (formAluno == null || formAluno.IsDisposed)
            {
                formAluno = new FormDataAluno();

                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
                int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formAluno.Height;
                int margemEsquerda = 0;
                formX -= margemEsquerda;
                if (formX < 0)
                {
                    formX = 0;
                }
                if (formX + formAluno.Width > screenWidth)
                {
                    formX = screenWidth - formAluno.Width;
                }
                if (formY < 0)
                {
                    formY = 0;
                }
                formAluno.StartPosition = FormStartPosition.Manual;
                formAluno.Location = new Point(formX, formY);
                formAluno.Show();
                formAluno.FormClosed += (s, args) => { formAluno = null; };
                formAluno.FormClosed += FormAluno_FormClosed;
            }
        }

        private void FormAluno_FormClosed(object sender, FormClosedEventArgs e)
        {
            CarregarAluno();
        }

        private void BtnAtualizar_Click(object sender, EventArgs e)
        {

            if (formAluno == null || formAluno.IsDisposed)
            {
                formAluno = new FormDataAluno();

                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
                int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formAluno.Height;
                int margemEsquerda = 0;
                formX -= margemEsquerda;
                if (formX < 0)
                {
                    formX = 0;
                }
                if (formX + formAluno.Width > screenWidth)
                {
                    formX = screenWidth - formAluno.Width;
                }
                if (formY < 0)
                {
                    formY = 0;
                }
                formAluno.StartPosition = FormStartPosition.Manual;
                formAluno.Location = new Point(formX, formY);
              
                if (DGV.SelectedRows.Count > 0)
                {
                    formAluno.AlunoId = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value);
                    formAluno.TextNome.Text = DGV.CurrentRow.Cells["Nome"].Value.ToString();
                    formAluno.TextSobreNome.Text = DGV.CurrentRow.Cells["Sobrenome"].Value.ToString();
                    formAluno.TextNumeroMatricula.Text = DGV.CurrentRow.Cells["NumeroEstudante"].Value.ToString();

                    formAluno.IdTurmaSelecionada = Convert.ToInt32(DGV.CurrentRow.Cells["IdTurma"].Value);
                   
                    formAluno.BtnCadastrar.Visible = false;
                    formAluno.BtnAtualizar.Visible = true;
                    formAluno.labelInfo.Text = "Atualizar aluno";
                }
                else
                {
                    MessageBox.Show("Selecione o Aluno que pretende atualizar e tente novamente!", "Falha ao atualizar", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }

                formAluno.FormClosed += (s, args) => { formAluno = null; };
                formAluno.FormClosed += FormAluno_FormClosed;
                formAluno.Show();
            }
        }
        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGV.CurrentRow == null) return;

                int id = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value);

                var confirm = MessageBox.Show(
                    "Deseja eliminar este aluno?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    var service = new AlunoService(new AlunoRepository(new ConnectionFactory()));

                    await service.Remover(id);

                    MessageBox.Show("Aluno eliminado!");

                    CarregarAluno();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
