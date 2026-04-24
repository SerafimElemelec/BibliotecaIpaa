using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using BibliotecaIpaa.Security;
using BibliotecaIpaa.Services.Auth;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.AddDatas
{
    public partial class FormDataTurma : Form
    {
        private int _turmaIdSelecionada;
        public FormDataTurma()
        {
            InitializeComponent();

            var user = SessionManager.UsuarioLogado;
            AplicarPermissoes(user.Role);
        }

        private void FormDataTurma_Load(object sender, EventArgs e)
        {
            CarregarClasses();
            CarregarPeriodos();
        }
        private void AplicarPermissoes(string role)
        {
            BtnCadastrar.Enabled = Permissoes.PodeCriar(role);
            BtnAtualizar.Enabled = Permissoes.PodeEditar(role);
        }
        private async void CarregarClasses()
        {
            var service = new ClasseService(new ClasseRepository(new ConnectionFactory()));

            var classes = await service.Listar();

            TextClasse.DataSource = classes.ToList();
            TextClasse.DisplayMember = "Nome";
            TextClasse.ValueMember = "Id";

            TextClasse.SelectedIndex = -1;
        }
        private async void CarregarPeriodos()
        {
            var service = new PeriodoService(new PeriodoRepository(new ConnectionFactory()));

            var periodos = await service.Listar();

            TextPeriodo.DataSource = periodos.ToList();
            TextPeriodo.DisplayMember = "Nome";
            TextPeriodo.ValueMember = "Id";

            TextPeriodo.SelectedIndex = -1;
        }
        private void BtnEncerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void BtnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var turma = new Turma
                {
                    Nome = TextTurma.Text,
                    IdClasse = Convert.ToInt32(TextClasse.SelectedValue),
                    IdPeriodo = Convert.ToInt32(TextPeriodo.SelectedValue)
                };

                var service = new TurmaService(new TurmaRepository(new ConnectionFactory()));

                await service.Criar(turma);

                MessageBox.Show("Turma criada com sucesso!");

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private async void BtnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                var turma = new Turma
                {
                    Id = _turmaIdSelecionada,
                    Nome = TextTurma.Text,
                    IdClasse = Convert.ToInt32(TextClasse.SelectedValue),
                    IdPeriodo = Convert.ToInt32(TextPeriodo.SelectedValue)
                };

                var service = new TurmaService(new TurmaRepository(new ConnectionFactory()));

                await service.Atualizar(turma);

                MessageBox.Show("Turma atualizada com sucesso!");

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void LimparCampos()
        {
            TextTurma.Clear();
            TextClasse.SelectedIndex = -1;
            TextPeriodo.SelectedIndex = -1;
        }
    }
}
