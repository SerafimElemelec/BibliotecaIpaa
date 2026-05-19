using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormListaAddClasses : Form
    {
        private ClasseService _service;
        private int _classeIdSelecionada;
        public FormListaAddClasses()
        {
            InitializeComponent();

            _service = new ClasseService(new ClasseRepository(new ConnectionFactory()));

            CarregarClasses();
        }
        private void FormListaAddClasses_Load(object sender, EventArgs e)
        {
        }
        public async void CarregarClasses()
        {
            var dados = await _service.Listar();

            DGVClasses.DataSource = dados;

            DGVClasses.ClearSelection();
            DGVClasses.CurrentCell = null;
        }
        private async void btn_cadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var classe = new Classe
                {
                    Nome = TextClasse.Text
                };

                await _service.Criar(classe);

                MessageBox.Show("Classe cadastrada com sucesso!");
                TextClasse.Text = "";
                CarregarClasses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
     
        private async void btn_atualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_classeIdSelecionada <= 0)
                {
                    MessageBox.Show("ID inválido.");
                    return;
                }

                var classe = new Classe
                {
                    Id = _classeIdSelecionada,
                    Nome = TextClasse.Text
                };

                await _service.Atualizar(classe);

                MessageBox.Show("Classe atualizada com sucesso!");
                TextClasse.Text = "";

                CarregarClasses();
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
                if (DGVClasses.CurrentRow == null)
                {
                    MessageBox.Show("Selecione uma classe.");
                    return;
                }

                var cellValue = DGVClasses.CurrentRow.Cells["Id"].Value;

                if (cellValue == null || cellValue == DBNull.Value)
                {
                    MessageBox.Show("ID inválido.");
                    return;
                }

                int id = Convert.ToInt32(cellValue);

                var confirm = MessageBox.Show(
                    "Deseja eliminar esta classe?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    await _service.Remover(id);

                    MessageBox.Show("Classe eliminada com sucesso!");
                    TextClasse.Text = "";
                    CarregarClasses();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DGVClasses_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = DGVClasses.Rows[e.RowIndex];

            _classeIdSelecionada = Convert.ToInt32(row.Cells["Id"].Value);
            TextClasse.Text = row.Cells["Nome"].Value.ToString();

            btn_atualizar.Visible = true;
            btn_cadastrar.Visible = false;
        }
    }
}
