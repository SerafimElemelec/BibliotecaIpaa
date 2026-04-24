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
        private FormDataTurma formAluno;
        public FormListaAluno()
        {
            InitializeComponent();
        }

        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            if (formAluno == null || formAluno.IsDisposed)
            {
                formAluno = new FormDataTurma();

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
            //throw new NotImplementedException();
        }

        private void BtnAtualizar_Click(object sender, EventArgs e)
        {

            if (formAluno == null || formAluno.IsDisposed)
            {
                formAluno = new FormDataTurma();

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
                if (DGV.SelectedRows.Count > 0)
                {
                    formAluno.labelId.Text = DGV.CurrentRow.Cells[0].Value.ToString();
                    formAluno.TextTurma.Text = DGV.CurrentRow.Cells[1].Value.ToString();
                    formAluno.TextClasse.Text = DGV.CurrentRow.Cells[2].Value.ToString();
                    formAluno.TextPeriodo.Text = DGV.CurrentRow.Cells[3].Value.ToString();


                    formAluno.BtnCadastrar.Visible = false;
                    formAluno.BtnAtualizar.Visible = true;
                    formAluno.labelnfo.Text = "Atualizar turma";
                }
                else
                {
                    MessageBox.Show("Selecione o Aluno que pretende atualizar e tente novamente!", "Falha ao atualizar", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }

                formAluno.FormClosed += (s, args) => { formAluno = null; };
                formAluno.FormClosed += FormAluno_FormClosed;
            }
        }
        private void BtnEliminar_Click(object sender, EventArgs e)
        {

        }
    }
}
