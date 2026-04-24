using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.AddDatas
{
    public partial class FormDataEmprestimo : Form
    {
        private int _emprestimoIdSelecionado;
        private Emprestimo _emprestimo;
        public FormDataEmprestimo()
        {
            InitializeComponent();
        }
        private void FormDataEmprestimo_Load(object sender, EventArgs e)
        {
            CarregarAlunos();
            CarregarLivros();
        }
        public FormDataEmprestimo(Emprestimo emprestimo)
        {
            InitializeComponent();
            _emprestimo = emprestimo;

            CarregarDados();
        }
        private void CarregarDados()
        {
            if (_emprestimo == null) return;

            TextSelecionarAluno.SelectedValue = _emprestimo.IdAluno;
            TextSelecionarLivro.SelectedValue = _emprestimo.IdLivro;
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
            TextSelecionarAluno.SelectedIndex = -1;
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
                    DataPrevista = DateTime.Now.AddDays(7),
                    Estado = "Ativo"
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

        private async void BtnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_emprestimo == null)
                {
                    MessageBox.Show("Selecione um empréstimo para devolver.");
                    return;
                }
                var service = new EmprestimoService(
                    new EmprestimoRepository(new ConnectionFactory()),
                    new LivroRepository(new ConnectionFactory())
                );

                _emprestimo.IdAluno = Convert.ToInt32(TextSelecionarAluno.SelectedValue);
                _emprestimo.IdLivro = Convert.ToInt32(TextSelecionarLivro.SelectedValue);

                await service.Devolver(_emprestimo);

                MessageBox.Show("Livro devolvido com sucesso!");
                this.Close();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LimparCampos()
        {
            TextSelecionarAluno.SelectedIndex = -1;
            TextSelecionarLivro.SelectedIndex = -1;
            TextEstado.SelectedIndex = -1;
            TextDataPrevista.Value = DateTime.Now;
        }
    }
}
