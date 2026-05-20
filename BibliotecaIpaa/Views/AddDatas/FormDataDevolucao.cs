using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views.AddDatas
{
    public partial class FormDataDevolucao : Form
    {
        public int _emprestimoIdSelecionado { get; set; }
        public int _IdLivro { get; set; }
        public FormDataDevolucao()
        {
            InitializeComponent();
        }
        //public void SetEmprestimo(Emprestimo emp)
        //{
        //    _emprestimo = emp;

        //    _emprestimoIdSelecionado = emp.Id;

        //    if (_emprestimoIdSelecionado <= 0)
        //    {
        //        MessageBox.Show("Erro: Empréstimo sem ID válido.");
        //        return;
        //    }

        //    DateTime minDate = TextDataDevolucao.MinDate;

        //    if (emp.DataDevolucao.HasValue &&
        //        emp.DataDevolucao.Value > minDate)
        //    {
        //        TextDataDevolucao.Value = emp.DataDevolucao.Value;
        //    }
        //    else
        //    {
        //        TextDataDevolucao.Value = DateTime.Now;
        //    }

        //    TextEstado.Text = emp.Estado ?? "";
        //}
        private async void BtnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                var emprestimo = new Emprestimo
                {
                    Id = Convert.ToInt32(labeId.Text),
                    DataDevolucao = Convert.ToDateTime(TextDataDevolucao.Value),
                    Estado = TextEstado.Text,
                    IdLivro = _IdLivro
                };

                var service = new EmprestimoService(
                    new EmprestimoRepository(new ConnectionFactory()),
                    new LivroRepository(new ConnectionFactory())
                );

                //var service = new EmprestimoService(new EmprestimoRepository(new ConnectionFactory()));

                await service.Devolver(emprestimo);

                MessageBox.Show("Livro devolvido com sucesso!");

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnEncerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
