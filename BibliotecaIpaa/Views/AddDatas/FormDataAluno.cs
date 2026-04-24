using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.AddDatas
{
    public partial class FormDataAluno : Form
    {
        private int _alunoIdSelecionado;
        public FormDataAluno()
        {
            InitializeComponent();
        }
        private void BtnEncerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void BtnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var aluno = new Aluno
                {
                    Nome = TextNome.Text,
                    Sobrenome = TextSobreNome.Text,
                    NumeroMatricula = TextNumeroMatricula.Text,
                    IdTurma = Convert.ToInt32(TextTurma.SelectedValue)
                };

                var service = new AlunoService(new AlunoRepository(new ConnectionFactory()));

                await service.Criar(aluno);

                MessageBox.Show("Aluno cadastrado com sucesso!");

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private async void BtnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                var aluno = new Aluno
                {
                    Id = _alunoIdSelecionado,
                    Nome = TextNome.Text,
                    Sobrenome = TextSobreNome.Text,
                    NumeroMatricula = TextNumeroMatricula.Text,
                    IdTurma = Convert.ToInt32(TextTurma.SelectedValue)
                };

                var service = new AlunoService(new AlunoRepository(new ConnectionFactory()));

                await service.Atualizar(aluno);

                MessageBox.Show("Aluno atualizado com sucesso!");

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private async void FormDataAluno_Load(object sender, EventArgs e)
        {
            var service = new TurmaService(new TurmaRepository(new ConnectionFactory()));

            var turmas = await service.Listar();

            TextTurma.DataSource = turmas.ToList();
            TextTurma.DisplayMember = "Nome";
            TextTurma.ValueMember = "Id";

            TextTurma.SelectedIndex = -1;
        }
        private void LimparCampos()
        {
            TextNome.Text = String.Empty;
            TextSobreNome.Text = String.Empty;
            TextNumeroMatricula.Text = String.Empty;
            TextTurma.SelectedIndex = -1;
        }
    }
}
