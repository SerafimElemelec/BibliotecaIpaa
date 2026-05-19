using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.AddDatas
{
    public partial class FormDataLivro : Form
    {
        //private int _livroIdSelecionado;
        public int IdCategoriaSelecionada { get; set; }
        public int LivroId { get; set; }
        public FormDataLivro()
        {
            InitializeComponent();
        }
        private void FormDataLivro_Load(object sender, EventArgs e)
        {
            CarregarCategorias();

        }
        private async void CarregarCategorias()
        {
            var service = new CategoriaService(new CategoriaRepository(new ConnectionFactory()));

            var categorias = await service.Listar();

            TextCategoria.DataSource = categorias.ToList();
            TextCategoria.DisplayMember = "Nome";
            TextCategoria.ValueMember = "Id";

            // 
            if (IdCategoriaSelecionada > 0)
            {
                TextCategoria.SelectedValue = IdCategoriaSelecionada;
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
                var livro = new Livro
                {
                    Titulo = TextTitulo.Text,
                    AnoPublicacao = Convert.ToInt32(TextAnoPublicacao.Text),
                    IdCategoria = Convert.ToInt32(TextCategoria.SelectedValue),
                    Quantidade = Convert.ToInt32(TextQuantidade.Text)
                };

                var service = new LivroService(new LivroRepository(new ConnectionFactory()));

                await service.Criar(livro);

                MessageBox.Show("Livro cadastrado com sucesso!");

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
                var livro = new Livro
                {
                    Id = LivroId,
                    Titulo = TextTitulo.Text,
                    AnoPublicacao = Convert.ToInt32(TextAnoPublicacao.Text),
                    IdCategoria = Convert.ToInt32(TextCategoria.SelectedValue),
                    Quantidade = Convert.ToInt32(TextQuantidade.Text)
                };

                var service = new LivroService(new LivroRepository(new ConnectionFactory()));

                await service.Atualizar(livro);

                MessageBox.Show("Livro atualizado com sucesso!");
                this.Close();

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void LimparCampos()
        {
            TextTitulo.Clear();
            TextAnoPublicacao.Clear();
            TextQuantidade.Clear();
            TextCategoria.SelectedIndex = -1;
        }
    }
}
