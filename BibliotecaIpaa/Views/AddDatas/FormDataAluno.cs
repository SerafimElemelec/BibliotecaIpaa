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
        public int AlunoId { get; set; }
        public int IdTurmaSelecionada { get; set; }
        public FormDataAluno()
        {
            InitializeComponent();
        }
        private async void FormDataAluno_Load(object sender, EventArgs e)
        {
            var service = new TurmaService(new TurmaRepository(new ConnectionFactory()));
            var turmas = await service.Listar();

            TextTurma.DataSource = turmas.ToList();
            TextTurma.DisplayMember = "Nome";
            TextTurma.ValueMember = "Id";

            // AQUI resolve o problema
            if (IdTurmaSelecionada > 0)
            {
                TextTurma.SelectedValue = IdTurmaSelecionada;
            }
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
                    Id = AlunoId,
                    Nome = TextNome.Text,
                    Sobrenome = TextSobreNome.Text,
                    NumeroMatricula = TextNumeroMatricula.Text,
                    IdTurma = Convert.ToInt32(TextTurma.SelectedValue)
                };

                var service = new AlunoService(new AlunoRepository(new ConnectionFactory()));

                await service.Atualizar(aluno);

                MessageBox.Show("Aluno atualizado com sucesso!");
                this.Close(); // Fechar o formulário depois de atualizar o aluno.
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

       
        private void LimparCampos()
        {
            TextNome.Text = String.Empty;
            TextSobreNome.Text = String.Empty;
            TextNumeroMatricula.Text = String.Empty;
            TextTurma.SelectedIndex = -1;
        }
    }
}
