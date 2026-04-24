using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Views;
using System;
using System.Windows.Forms;

namespace BibliotecaIpaa
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var factory = new ConnectionFactory();

            var alunoRepo = new AlunoRepository(factory);
            var turmaRepo = new TurmaRepository(factory);
            var livroRepo = new LivroRepository(factory);
            var emprestimoRepo = new EmprestimoRepository(factory);

            var alunoService = new AlunoService(alunoRepo);
            var turmaService = new TurmaService(turmaRepo);
            var livroService = new LivroService(livroRepo);
            var emprestimoService = new EmprestimoService(emprestimoRepo, livroRepo);


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form_Login());
        }
    }
}
