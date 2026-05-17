using BibliotecaIpaa.Security;
using BibliotecaIpaa.Views.AddDatas;
using BibliotecaIpaa.Views.Datas;
using System;
using System.Windows.Forms;

namespace BibliotecaIpaa.Views
{
    public partial class Form_Principal : Form
    {
        //private Usuario _usuario;

        public Form_Principal()
        {
            InitializeComponent();

            panel_detalhes_relatorios.Visible = false;
            panel_datalhes_devolucoes.Visible = false;
            panel_vendas_detalhes.Visible = false;

            //_usuario = usuario;
        }
        private void Form_Principal_Load(object sender, EventArgs e)
        {
            var user = SessionManager.UsuarioLogado;
            if (user == null)
            {
                MessageBox.Show("Sessão expirada.");
                this.Close();
                return;
            }
            labelRole.Text = SessionManager.UsuarioLogado.Role;
            labelNome.Text = SessionManager.UsuarioLogado.Nome;

            AplicarPermissoes(user.Role);
        }

        private void AplicarPermissoes(string role)
        {
            // BOTÕES CRUD
            //btnAdicionar.Enabled = Permissoes.PodeCriar(role);
            //btnEditar.Enabled = Permissoes.PodeEditar(role);
            //btnExcluir.Enabled = Permissoes.PodeExcluir(role);

            // VISUALIZAÇÃO
            //dataGridView1.Enabled = Permissoes.PodeVisualizar(role);

            // MENU
            //menuUsuarios.Visible = role == RolePadrao.Admin;
        }
        #region Método para exibir os formulários
        private void AbrirPainelConteudo(object AbrirFormularios)
        {
            // Função para abrir todos os formulários.
            if (this.panel_centro.Controls.Count > 0)
                this.panel_centro.Controls.RemoveAt(0);
            Form fh = AbrirFormularios as Form;
            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;
            this.panel_centro.Controls.Add(fh);
            this.panel_centro.Tag = fh;
            fh.Show();
        }
        #endregion

        private void btn_categoria_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Sem permissão", "Erro de acesso", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);

            AbrirPainelConteudo(new FormListaAddCategoria());
            panel_detalhes_relatorios.Visible = false;
            panel_datalhes_devolucoes.Visible = false;
            panel_vendas_detalhes.Visible = false;
        }

        private void iconButton5_Click(object sender, EventArgs e)
        {
            panel_vendas_detalhes.Visible = !panel_vendas_detalhes.Visible;
            panel_detalhes_relatorios.Visible = false;
            panel_datalhes_devolucoes.Visible = false;
        }
        private void btn_devolucoes_Click(object sender, EventArgs e)
        {
            panel_datalhes_devolucoes.Visible = !panel_datalhes_devolucoes.Visible;
            panel_vendas_detalhes.Visible = false;
            panel_detalhes_relatorios.Visible = false;
        }
        private void btn_relatorio_Click(object sender, EventArgs e)
        {
            panel_detalhes_relatorios.Visible = !panel_detalhes_relatorios.Visible;
            panel_datalhes_devolucoes.Visible = false;
            panel_vendas_detalhes.Visible = false;
        }

        private void btn_vendas_Click(object sender, EventArgs e)
        {
            AbrirPainelConteudo(new FormListaLivro());
            panel_detalhes_relatorios.Visible = false;
            panel_datalhes_devolucoes.Visible = false;
            panel_vendas_detalhes.Visible = false;
        }

        private void iconButton3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sem permissão", "Erro de acesso", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);

            //AbrirPainelConteudo(new FormListaDataLivroAutor());
            //panel_detalhes_relatorios.Visible = false;
            //panel_datalhes_devolucoes.Visible = false;
            //panel_vendas_detalhes.Visible = false;
        }


        private void btn_relatorios_vendas_Click(object sender, EventArgs e)
        {
            //AbrirPainelConteudo(new Formularios.Relatorios.Form_Relatorio_Venda());
        }

        private void BtnTurmas_Click_1(object sender, EventArgs e)
        {
            AbrirPainelConteudo(new FormListaTurma());
            panel_detalhes_relatorios.Visible = false;
            panel_datalhes_devolucoes.Visible = false;
            panel_vendas_detalhes.Visible = false;
            //MessageBox.Show("Sem permissão", "Erro de acesso", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
        }

        private void BtnAluno_Click(object sender, EventArgs e)
        {
            AbrirPainelConteudo(new FormListaAluno());
            panel_detalhes_relatorios.Visible = false;
            panel_datalhes_devolucoes.Visible = false;
            panel_vendas_detalhes.Visible = false;
        }

        private void btn_produtos_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sem permissão", "Erro de acesso", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);

            //AbrirPainelConteudo(new FormListaAddClasses());
            //panel_detalhes_relatorios.Visible = false;
            //panel_datalhes_devolucoes.Visible = false;
            //panel_vendas_detalhes.Visible = false;
        }

        private void BtnPeriodos_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sem permissão", "Erro de acesso", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);

            //AbrirPainelConteudo(new FormListaAddPeriodo());
            //panel_detalhes_relatorios.Visible = false;
            //panel_datalhes_devolucoes.Visible = false;
            //panel_vendas_detalhes.Visible = false;
        }

        private void BtnLivrosAutores_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sem permissão", "Erro de acesso", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);

            //AbrirPainelConteudo(new FormListaDataLivroAutor());
            //panel_detalhes_relatorios.Visible = false;
            //panel_datalhes_devolucoes.Visible = false;
            //panel_vendas_detalhes.Visible = false;
        }

        private void BtnEmprestimos_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sem permissão", "Erro de acesso", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);

            //AbrirPainelConteudo(new FormListaEmprestimo());
            //panel_detalhes_relatorios.Visible = false;
            //panel_datalhes_devolucoes.Visible = false;
            //panel_vendas_detalhes.Visible = false;
        }

        private void BtnUsuarios_Click(object sender, EventArgs e)
        {
            AbrirPainelConteudo(new FormListaUsuario());
        }

        private void iconButton12_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tens a certeza de terminar sessão?", "Estás prestes a terminar a sessão", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Form_Login login = new Form_Login();
                login.Show();
                this.Hide();
            }
        }
    }
}
