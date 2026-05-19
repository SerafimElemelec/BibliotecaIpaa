using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormListaAddCategoria : Form
    {
        private int _categoriaIdSelecionada;
        public FormListaAddCategoria()
        {
            InitializeComponent();
        }
        private void FormListaAddCategoria_Load(object sender, EventArgs e)
        {
            CarregarCategorias();

            //RenomearTitulos();
        }
        private void RenomearTitulos()
        {
            DGVCategorias.Columns["3"].Visible = false;
        }
        public async void CarregarCategorias()
        {
            var service = new CategoriaService(new CategoriaRepository(new ConnectionFactory()));

            var lista = await service.Listar();

            DGVCategorias.DataSource = lista.ToList();
            DGVCategorias.ClearSelection();
        }
        private async void btn_cadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var categoria = new Categoria
                {
                    Nome = TextCategoria.Text
                };

                var service = new CategoriaService(new CategoriaRepository(new ConnectionFactory()));

                await service.Criar(categoria);

                MessageBox.Show("Categoria criada com sucesso!");

                TextCategoria.Clear();
                CarregarCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btn_atualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGVCategorias.CurrentRow == null) return;

                var categoria = new Categoria
                {
                    Id = Convert.ToInt32(DGVCategorias.CurrentRow.Cells["Id"].Value),
                    Nome = TextCategoria.Text
                };

                var service = new CategoriaService(new CategoriaRepository(new ConnectionFactory()));

                await service.Atualizar(categoria);

                MessageBox.Show("Categoria atualizada!");

                TextCategoria.Clear();
                CarregarCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btn_eliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGVCategorias.CurrentRow == null) return;

                int id = Convert.ToInt32(DGVCategorias.CurrentRow.Cells["Id"].Value);

                var confirm = MessageBox.Show(
                    "Deseja eliminar esta categoria?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    var service = new CategoriaService(new CategoriaRepository(new ConnectionFactory()));

                    await service.Remover(id);

                    MessageBox.Show("Categoria eliminada!");

                    CarregarCategorias();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DGVCategorias_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DGVCategorias.CurrentRow == null) return;

            _categoriaIdSelecionada =
                Convert.ToInt32(DGVCategorias.CurrentRow.Cells["Id"].Value.ToString());

            TextCategoria.Text =
                DGVCategorias.CurrentRow.Cells["Nome"].Value.ToString();


            btn_atualizar.Visible = true;
            btn_cadastrar.Visible = false;
        }
    }
}
