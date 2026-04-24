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
            toolTip1.SetToolTip(btn_cadastrar, "Registrar");
            toolTip1.SetToolTip(btn_atualizar, "Atualizar");
            toolTip1.SetToolTip(btn_eliminar, "Eliminar");

            _service = new ClasseService(new ClasseRepository(new ConnectionFactory()));

            DGVClasses.CellEndEdit += DGVClasses_CellEndEdit;
            CarregarClasses();
        }
        private void FormListaAddClasses_Load(object sender, EventArgs e)
        {
            DGVClasses.ReadOnly = false;
            DGVClasses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGVClasses.MultiSelect = false;
            DGVClasses.EditMode = DataGridViewEditMode.EditOnEnter;

            //DGVClasses.Columns["Id"].ReadOnly = true;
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
                if (DGVClasses.CurrentRow == null)
                {
                    MessageBox.Show("Selecione uma classe.");
                    return;
                }

                var idValue = DGVClasses.CurrentRow.Cells["Id"].Value;

                if (idValue == null)
                {
                    MessageBox.Show("ID inválido.");
                    return;
                }

                var classe = new Classe
                {
                    Id = Convert.ToInt32(idValue),
                    Nome = TextClasse.Text
                };

                await _service.Atualizar(classe);

                MessageBox.Show("Classe atualizada com sucesso!");
                TextClasse.Text = "";

                CarregarClasses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (DGVClasses.CurrentRow == null) return;

            _classeIdSelecionada = Convert.ToInt32(DGVClasses.CurrentRow.Cells[0].Value.ToString());
            TextClasse.Text = DGVClasses.CurrentRow.Cells[1].Value.ToString();

        }
        private async void DGVClasses_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    var row = DGVClasses.Rows[e.RowIndex];

            //    var id = Convert.ToInt32(row.Cells["Id"].Value);
            //    var nome = row.Cells["Nome"].Value?.ToString();

            //    if (string.IsNullOrWhiteSpace(nome))
            //    {
            //        MessageBox.Show("Nome não pode ser vazio.");
            //        return;
            //    }

            //    var classe = new Classe
            //    {
            //        Id = id,
            //        Nome = nome
            //    };

            //    await _service.Atualizar(classe);

            //    MessageBox.Show("Atualizado com sucesso!");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message, "Erro");

            //}
        }
    }
}
