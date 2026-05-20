using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Repositorios.Dashboard;
using BibliotecaIpaa.Services;
using BibliotecaIpaa.Services.DasboardServices;
using BibliotecaIpaa.Views.ExportarParaExcel;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormPainelAdministrativo : Form
    {

        private DashboardService _service;
        private DashboardResumoService _serviceResume;
        public FormPainelAdministrativo()
        {
            InitializeComponent();

            _service = new DashboardService(
             new RelatorioRepository(new ConnectionFactory())
              );

            _serviceResume = new DashboardResumoService(
                new DashboardResumoRepository(new ConnectionFactory())
                );
        }
        private async void FormPainelAdministrativo_Load(object sender, EventArgs e)
        {
           await CarregarDataGrids();
           await CarregarDashboard();
        }
        private async Task CarregarDataGrids()
        {
            // Top10
            var Top10dados = await _service.Top10();

            DGV10LivrosMaisEmprestados.DataSource = Top10dados;

            DGV10LivrosMaisEmprestados.ClearSelection();
            DGV10LivrosMaisEmprestados.CurrentCell = null;


            //PorMes
            var PorMesdados = await _service.PorMes();

            DGVLivrosMaisEmprestados.DataSource = PorMesdados;

            DGVLivrosMaisEmprestados.ClearSelection();
            DGVLivrosMaisEmprestados.CurrentCell = null;



            //Top3PorMes 
            var Top3PorMesdados = await _service.Top3PorMes();

            DGVTop3CadaMes.DataSource = Top3PorMesdados;

            DGVTop3CadaMes.ClearSelection();
            DGVTop3CadaMes.CurrentCell = null;


            //TopAlunos 

            var TopAlunosdados = await _service.TopAlunos();

            DGVAlunosQueMaisEmprestam.DataSource = TopAlunosdados;

            DGVAlunosQueMaisEmprestam.ClearSelection();
            DGVAlunosQueMaisEmprestam.CurrentCell = null;
            //
        }
        private async Task CarregarDashboard()
        {
            var dados = await _serviceResume.GetResumo();

            lblCategorias.Text = dados.TotalCategorias.ToString();
            lblAutores.Text = dados.TotalAutores.ToString();
            lblUsuarios.Text = dados.TotalUsuarios.ToString();
            lblEmprestimos.Text = dados.TotalEmprestimos.ToString();
            lblAlunos.Text = dados.TotalAlunos.ToString();
            lblLivros.Text = dados.TotalLivros.ToString();
        }

        private void BtnExportTop10_Click(object sender, EventArgs e)
        {
            if (DGV10LivrosMaisEmprestados.Rows.Count == 0)
            {
                MessageBox.Show("Sem dados para exportar.");
                return;
            }
            ExcelExporter.Exportar(DGV10LivrosMaisEmprestados, "Top10_Livros");
        }

        private void BtnExportPorMes_Click(object sender, EventArgs e)
        {
            if (DGVLivrosMaisEmprestados.Rows.Count == 0)
            {
                MessageBox.Show("Sem dados para exportar.");
                return;
            }
            ExcelExporter.Exportar(DGVLivrosMaisEmprestados, "Livros_Por_Mes");
        }

        private void BtnTop3_Click(object sender, EventArgs e)
        {
            if (DGVTop3CadaMes.Rows.Count == 0)
            {
                MessageBox.Show("Sem dados para exportar.");
                return;
            }
            ExcelExporter.Exportar(DGVTop3CadaMes, "Top3_Por_Mes");
        }

        private void BtnExportAlunos_Click(object sender, EventArgs e)
        {
            if (DGVAlunosQueMaisEmprestam.Rows.Count == 0)
            {
                MessageBox.Show("Sem dados para exportar.");
                return;
            }
            ExcelExporter.Exportar(DGVAlunosQueMaisEmprestam, "Top_Alunos");
        }
    }
}
