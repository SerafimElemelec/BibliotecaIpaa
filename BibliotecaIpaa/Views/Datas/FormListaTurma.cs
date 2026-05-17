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
                formTurma.Show();

                if (DGV.SelectedRows.Count > 0)
                {
                    formTurma.labelId.Text = DGV.CurrentRow.Cells[0].Value.ToString();
                    formTurma.TextTurma.Text = DGV.CurrentRow.Cells[1].Value.ToString();
                    formTurma.TextClasse.Text = DGV.CurrentRow.Cells[2].Value.ToString();
                    formTurma.TextPeriodo.Text = DGV.CurrentRow.Cells[3].Value.ToString();
                    

                    formTurma.BtnCadastrar.Visible = false;
                    formTurma.BtnAtualizar.Visible = true;
                    formTurma.labelnfo.Text = "Atualizar turma";
                }
                else {
                    MessageBox.Show("Selecione a Turma que pretende atualizar e tente novamente!", "Falha ao atualizar", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }
                formTurma.FormClosed += (s, args) => { formTurma = null; };
                formTurma.FormClosed += FormTurma_FormClosed;
            }
        }
    }
}
