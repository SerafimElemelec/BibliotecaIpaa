using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormListaAddAutor : Form
    {
        private int _autorIdSelecionada;
        public FormListaAddAutor()
        {
            InitializeComponent();
        }
        private void FormListaAddAutor_Load(object sender, EventArgs e)
        {
            CarregarAutores();
        }
        public async void CarregarAutores()
        {
            var service = new AutorService(new AutorRepository(new ConnectionFactory()));

            var lista = await service.Listar();

            DGV.DataSource = lista.ToList();
            DGV.ClearSelection();
        }

        private async void btn_cadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var autor = new Autor
                {
                    Nome = TextAutor.Text
                };

                var service = new AutorService(new AutorRepository(new ConnectionFactory()));

                await service.Criar(autor);

                MessageBox.Show("Autor criado com sucesso!");

                TextAutor.Clear();

                CarregarAutores();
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
                if (DGV.CurrentRow == null) return;

                var autor = new Autor
                {
                    Id = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value),
                    Nome = TextAutor.Text
                };

                var service = new AutorService(new AutorRepository(new ConnectionFactory()));

                await service.Atualizar(autor);

                MessageBox.Show("Autor atualizado!");

                TextAutor.Clear();

                btn_atualizar.Visible = false;
                btn_cadastrar.Visible = true;

                CarregarAutores();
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
                if (DGV.CurrentRow == null) return;

                int id = Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value);

                var confirm = MessageBox.Show(
                    "Deseja eliminar este autor?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    var service = new AutorService(new AutorRepository(new ConnectionFactory()));

                    await service.Remover(id);

                    MessageBox.Show("Autor eliminado!");

                    CarregarAutores();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DGV_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DGV.CurrentRow == null) return;

            _autorIdSelecionada =
                Convert.ToInt32(DGV.CurrentRow.Cells["Id"].Value.ToString());

            TextAutor.Text =
                DGV.CurrentRow.Cells["Nome"].Value.ToString();


            btn_atualizar.Visible = true;
            btn_cadastrar.Visible = false;
        }
    }
}
