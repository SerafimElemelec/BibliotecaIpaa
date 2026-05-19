using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormListaAddPeriodo : Form
    {
        private int _peridoIdSelecionada;
        public FormListaAddPeriodo()
        {
            InitializeComponent();
        }
        private void FormListaAddPeriodo_Load(object sender, EventArgs e)
        {
            CarregarPeriodos();
        }
        public async void CarregarPeriodos()
        {
            var service = new PeriodoService(new PeriodoRepository(new ConnectionFactory()));

            var lista = await service.Listar();

            DGVPeridos.DataSource = lista.ToList();
            DGVPeridos.ClearSelection();

            DGVPeridos.Columns["Turmas"].Visible = false;
        }
        private async void btn_cadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                var periodo = new Periodo
                {
                    Nome = TextNomePeriodo.Text
                };

                var service = new PeriodoService(new PeriodoRepository(new ConnectionFactory()));

                await service.Criar(periodo);

                MessageBox.Show("Período criado com sucesso!");

                TextNomePeriodo.Clear();
                CarregarPeriodos();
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
                if (DGVPeridos.CurrentRow == null) return;

                var periodo = new Periodo
                {
                    Id = Convert.ToInt32(DGVPeridos.CurrentRow.Cells["Id"].Value),
                    Nome = TextNomePeriodo.Text
                };

                var service = new PeriodoService(new PeriodoRepository(new ConnectionFactory()));

                await service.Atualizar(periodo);

                MessageBox.Show("Período atualizado!");

                TextNomePeriodo.Clear();
                CarregarPeriodos();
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
                if (DGVPeridos  .CurrentRow == null) return;

                int id = Convert.ToInt32(DGVPeridos.CurrentRow.Cells["Id"].Value);

                var confirm = MessageBox.Show(
                    "Deseja eliminar este período?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    var service = new PeriodoService(new PeriodoRepository(new ConnectionFactory()));

                    await service.Remover(id);

                    MessageBox.Show("Período eliminado!");

                    CarregarPeriodos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DGVPeridos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DGVPeridos.CurrentRow == null) return;

            _peridoIdSelecionada = Convert.ToInt32(DGVPeridos.CurrentRow.Cells["Id"].Value.ToString());

            TextNomePeriodo.Text = DGVPeridos.CurrentRow.Cells["Nome"].Value.ToString();

            btn_atualizar.Visible = true;
            btn_cadastrar.Visible = false;
        }
    }
}
