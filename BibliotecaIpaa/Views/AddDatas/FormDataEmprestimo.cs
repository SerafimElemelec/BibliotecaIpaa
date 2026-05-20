using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.AddDatas
{
    public partial class FormDataEmprestimo : Form
    {

        public FormDataEmprestimo()
        {
            InitializeComponent();
        }
        private void FormDataEmprestimo_Load(object sender, EventArgs e)
        {
            CarregarAlunos();
            CarregarLivros();
        }
        private async void CarregarLivros()
        {
            var service = new LivroService(new LivroRepository(new ConnectionFactory()));

            var livros = await service.Listar();

            var disponiveis = livros.Where(x => x.Quantidade > 0).ToList();

            TextSelecionarLivro.DataSource = disponiveis;
            TextSelecionarLivro.DisplayMember = "Titulo";
            TextSelecionarLivro.ValueMember = "Id";
            TextSelecionarLivro.SelectedIndex = -1;
        }
        private async void CarregarAlunos()
        {
            var service = new AlunoService(new AlunoRepository(new ConnectionFactory()));

            var alunos = await service.Listar();

            TextSelecionarAluno.DataSource = alunos.ToList();
            TextSelecionarAluno.DisplayMember = "NomeCompleto";
            TextSelecionarAluno.ValueMember = "Id";

            TextSelecionarAluno.Text = "";
        }
        private void BtnEncerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private async void BtnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var service = new EmprestimoService(
                    new EmprestimoRepository(new ConnectionFactory()),
                    new LivroRepository(new ConnectionFactory())
                );

                var novo = new Emprestimo
                {
                    IdAluno = Convert.ToInt32(TextSelecionarAluno.SelectedValue),
                    IdLivro = Convert.ToInt32(TextSelecionarLivro.SelectedValue),
                    DataPrevista = TextDataPrevista.Value,
                    Estado = "Emprestado"
                };

                await service.Criar(novo);

                MessageBox.Show("Empréstimo registado com sucesso!");
                LimparCampos();
                //this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // =========================  // DEVOLVER LIVRO // =========================

        private void LimparCampos()
        {
            TextSelecionarAluno.SelectedIndex = -1;
            TextSelecionarLivro.SelectedIndex = -1;
            TextDataPrevista.Value = DateTime.Now;
        }
    }
}
