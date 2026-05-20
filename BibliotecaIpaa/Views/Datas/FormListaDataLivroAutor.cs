using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormListaDataLivroAutor : Form
    {
        private int IdAutor { get; set; }
        private int IdLivro { get; set; }

        public FormListaDataLivroAutor()
        {
            InitializeComponent();
        }
        private void FormListaDataLivroAutor_Load(object sender, EventArgs e)
        {
            CarregarAutores();
            CarregarLivros();

            CarregarRelacoes();
        }
        private async void CarregarAutores()
        {
            var service = new AutorService(new AutorRepository(new ConnectionFactory()));

            var lista = await service.Listar();

            TextSelecionarAutor.DataSource = lista.ToList();
            TextSelecionarAutor.DisplayMember = "Nome";
            TextSelecionarAutor.ValueMember = "Id";

            TextSelecionarAutor.SelectedIndex = -1;
        }
        private async void CarregarLivros()
        {
            var service = new LivroService(new LivroRepository(new ConnectionFactory()));

            var lista = await service.Listar();

            TextSelecionarLivro.DataSource = lista.ToList();
            TextSelecionarLivro.DisplayMember = "Titulo";
            TextSelecionarLivro.ValueMember = "Id";

            TextSelecionarLivro.SelectedIndex = -1;
        }
        private async void CarregarRelacoes()
        {
            var service = new AutorLivroService(
                new LivroAutorRepository(new ConnectionFactory())
            );

            var lista = await service.Listar();

            DGV.DataSource = lista.ToList();
            DGV.ClearSelection();

            DGV.Columns["IdAutor"].Visible = false;
            DGV.Columns["IdLivro"].Visible = false;
        }
        private async void btn_cadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var relacao = new AutorLivro
                {
                    IdLivro = Convert.ToInt32(TextSelecionarLivro.SelectedValue),
                    IdAutor = Convert.ToInt32(TextSelecionarAutor.SelectedValue)
                };

                var service = new AutorLivroService(
                              new LivroAutorRepository(new ConnectionFactory()));

                await service.Criar(relacao);

                MessageBox.Show("Relação criada com sucesso!");

                TextSelecionarAutor.Text = "";
                TextSelecionarLivro.Text = "";

                CarregarRelacoes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btn_atualizar_Click(object sender, EventArgs e)
        {

        }

        private async void btn_eliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGV.CurrentRow == null) return;

                 IdLivro = Convert.ToInt32(DGV.CurrentRow.Cells["IdLivro"].Value);
                 IdAutor = Convert.ToInt32(DGV.CurrentRow.Cells["IdAutor"].Value);

                var confirm = MessageBox.Show(
                    "Deseja eliminar esta relação?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {

                    var service = new AutorLivroService(
                                  new LivroAutorRepository(new ConnectionFactory()));

                    await service.Remover(IdLivro, IdAutor);

                    MessageBox.Show("Relação eliminada!");

                    CarregarRelacoes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DGV_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (DGV.CurrentRow == null) return;

            //TextSelecionarLivro.SelectedValue =
            //    Convert.ToInt32(DGV.CurrentRow.Cells["IdLivro"].Value);

            //TextSelecionarAutor.SelectedValue =
            //    Convert.ToInt32(DGV.CurrentRow.Cells["IdAutor"].Value);
        }
    }
}
