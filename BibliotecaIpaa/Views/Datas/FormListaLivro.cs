using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Views.AddDatas;
using System.Drawing;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.Datas
{
    public partial class FormListaLivro : Form
    {
        // Campo para armazenar o formulário aberto
        private FormDataLivro formLivro;
        private LivroService _service;
        public FormListaLivro()
        {
            InitializeComponent();

            _service = new LivroService(new LivroRepository(new ConnectionFactory()));

            CarregarLivro();
        }
        public async void CarregarLivro()
        {
            var dados = await _service.Listar();

            DGV.DataSource = dados;

            DGV.ClearSelection();
            DGV.CurrentCell = null;
        }

        private void BtnCadastrar_Click(object sender, System.EventArgs e)
        {
            if (formLivro == null || formLivro.IsDisposed)
            {
                formLivro = new FormDataLivro();

                Point buttonPosition = this.BtnCadastrar.PointToScreen(Point.Empty);
                int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
                int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
                int formX = buttonPosition.X;
                int formY = buttonPosition.Y - formLivro.Height;
                int margemEsquerda = 0;
                formX -= margemEsquerda;
                if (formX < 0)
                {
                    formX = 0;
                }
                if (formX + formLivro.Width > screenWidth)
                {
                    formX = screenWidth - formLivro.Width;
                }
                if (formY < 0)
                {
                    formY = 0;
                }
                formLivro.StartPosition = FormStartPosition.Manual;
                formLivro.Location = new Point(formX, formY);
                formLivro.Show();
                formLivro.FormClosed += (s, args) => { formLivro = null; };
                formLivro.FormClosed += FormLivro_FormClosed; ;
            }
        }
        private void FormLivro_FormClosed(object sender, FormClosedEventArgs e)
        {
            CarregarLivro();
        }
    }
}
