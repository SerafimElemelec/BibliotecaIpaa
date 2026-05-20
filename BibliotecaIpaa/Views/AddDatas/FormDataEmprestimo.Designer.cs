namespace BibliotecaIpaa.Views.AddDatas
{
    partial class FormDataEmprestimo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.BtnEncerrar = new FontAwesome.Sharp.IconButton();
            this.labelInfo = new System.Windows.Forms.Label();
            this.BtnCadastrar = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TextSelecionarAluno = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.TextSelecionarLivro = new Guna.UI2.WinForms.Guna2ComboBox();
            this.TextDataPrevista = new RJCodeAdvance.RJControls.RJDatePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.panel1.Controls.Add(this.BtnEncerrar);
            this.panel1.Controls.Add(this.labelInfo);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(466, 39);
            this.panel1.TabIndex = 5;
            // 
            // BtnEncerrar
            // 
            this.BtnEncerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEncerrar.FlatAppearance.BorderSize = 0;
            this.BtnEncerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEncerrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEncerrar.IconChar = FontAwesome.Sharp.IconChar.CircleXmark;
            this.BtnEncerrar.IconColor = System.Drawing.Color.Tomato;
            this.BtnEncerrar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnEncerrar.IconSize = 30;
            this.BtnEncerrar.Location = new System.Drawing.Point(421, 3);
            this.BtnEncerrar.Name = "BtnEncerrar";
            this.BtnEncerrar.Size = new System.Drawing.Size(33, 33);
            this.BtnEncerrar.TabIndex = 59;
            this.BtnEncerrar.UseVisualStyleBackColor = true;
            this.BtnEncerrar.Click += new System.EventHandler(this.BtnEncerrar_Click);
            // 
            // labelInfo
            // 
            this.labelInfo.AutoSize = true;
            this.labelInfo.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInfo.ForeColor = System.Drawing.Color.DodgerBlue;
            this.labelInfo.Location = new System.Drawing.Point(12, 10);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(182, 19);
            this.labelInfo.TabIndex = 58;
            this.labelInfo.Text = "Adicionar empréstimo";
            // 
            // BtnCadastrar
            // 
            this.BtnCadastrar.Animated = true;
            this.BtnCadastrar.AnimatedGIF = true;
            this.BtnCadastrar.AutoRoundedCorners = true;
            this.BtnCadastrar.BorderRadius = 21;
            this.BtnCadastrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCadastrar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.BtnCadastrar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.BtnCadastrar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.BtnCadastrar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.BtnCadastrar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCadastrar.ForeColor = System.Drawing.Color.White;
            this.BtnCadastrar.Location = new System.Drawing.Point(310, 322);
            this.BtnCadastrar.Name = "BtnCadastrar";
            this.BtnCadastrar.Size = new System.Drawing.Size(133, 45);
            this.BtnCadastrar.TabIndex = 91;
            this.BtnCadastrar.Text = "Adicionar";
            this.BtnCadastrar.Click += new System.EventHandler(this.BtnCadastrar_Click);
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.guna2Separator1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.guna2Separator1.Location = new System.Drawing.Point(-18, 303);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(484, 13);
            this.guna2Separator1.TabIndex = 90;
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label8.ForeColor = System.Drawing.Color.Tomato;
            this.label8.Location = new System.Drawing.Point(19, 333);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(250, 19);
            this.label8.TabIndex = 89;
            this.label8.Text = "os campos com (*) são obrigatórios";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Tomato;
            this.label7.Location = new System.Drawing.Point(158, 54);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(16, 19);
            this.label7.TabIndex = 95;
            this.label7.Text = "*";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkGray;
            this.label4.Location = new System.Drawing.Point(19, 52);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(142, 21);
            this.label4.TabIndex = 94;
            this.label4.Text = "Selecionar aluno:";
            // 
            // TextSelecionarAluno
            // 
            this.TextSelecionarAluno.BackColor = System.Drawing.Color.Transparent;
            this.TextSelecionarAluno.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextSelecionarAluno.BorderRadius = 2;
            this.TextSelecionarAluno.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.TextSelecionarAluno.DropDownHeight = 250;
            this.TextSelecionarAluno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TextSelecionarAluno.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.TextSelecionarAluno.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextSelecionarAluno.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextSelecionarAluno.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextSelecionarAluno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.TextSelecionarAluno.IntegralHeight = false;
            this.TextSelecionarAluno.ItemHeight = 30;
            this.TextSelecionarAluno.Location = new System.Drawing.Point(23, 78);
            this.TextSelecionarAluno.Name = "TextSelecionarAluno";
            this.TextSelecionarAluno.Size = new System.Drawing.Size(420, 36);
            this.TextSelecionarAluno.TabIndex = 93;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Tomato;
            this.label1.Location = new System.Drawing.Point(145, 141);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(16, 19);
            this.label1.TabIndex = 98;
            this.label1.Text = "*";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkGray;
            this.label3.Location = new System.Drawing.Point(19, 139);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 21);
            this.label3.TabIndex = 97;
            this.label3.Text = "Selecionar livro:";
            // 
            // TextSelecionarLivro
            // 
            this.TextSelecionarLivro.BackColor = System.Drawing.Color.Transparent;
            this.TextSelecionarLivro.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextSelecionarLivro.BorderRadius = 2;
            this.TextSelecionarLivro.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.TextSelecionarLivro.DropDownHeight = 250;
            this.TextSelecionarLivro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TextSelecionarLivro.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.TextSelecionarLivro.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextSelecionarLivro.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextSelecionarLivro.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextSelecionarLivro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.TextSelecionarLivro.IntegralHeight = false;
            this.TextSelecionarLivro.ItemHeight = 30;
            this.TextSelecionarLivro.Location = new System.Drawing.Point(23, 165);
            this.TextSelecionarLivro.Name = "TextSelecionarLivro";
            this.TextSelecionarLivro.Size = new System.Drawing.Size(420, 36);
            this.TextSelecionarLivro.TabIndex = 96;
            // 
            // TextDataPrevista
            // 
            this.TextDataPrevista.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.TextDataPrevista.BorderSize = 0;
            this.TextDataPrevista.CalendarFont = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextDataPrevista.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextDataPrevista.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.TextDataPrevista.Location = new System.Drawing.Point(23, 250);
            this.TextDataPrevista.MinimumSize = new System.Drawing.Size(4, 35);
            this.TextDataPrevista.Name = "TextDataPrevista";
            this.TextDataPrevista.Size = new System.Drawing.Size(420, 35);
            this.TextDataPrevista.SkinColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextDataPrevista.TabIndex = 99;
            this.TextDataPrevista.TextColor = System.Drawing.Color.White;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Tomato;
            this.label5.Location = new System.Drawing.Point(139, 225);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(16, 19);
            this.label5.TabIndex = 102;
            this.label5.Text = "*";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DarkGray;
            this.label10.Location = new System.Drawing.Point(19, 224);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(122, 21);
            this.label10.TabIndex = 103;
            this.label10.Text = "Data prevista:";
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.AnimateWindow = true;
            this.guna2BorderlessForm1.AnimationInterval = 300;
            this.guna2BorderlessForm1.AnimationType = Guna.UI2.WinForms.Guna2BorderlessForm.AnimateWindowType.AW_VER_NEGATIVE;
            this.guna2BorderlessForm1.BorderRadius = 5;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 1D;
            this.guna2BorderlessForm1.ShadowColor = System.Drawing.Color.SlateGray;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // FormDataEmprestimo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(466, 381);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.TextDataPrevista);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TextSelecionarLivro);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TextSelecionarAluno);
            this.Controls.Add(this.BtnCadastrar);
            this.Controls.Add(this.guna2Separator1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "FormDataEmprestimo";
            this.Text = "FormDataEmprestimo";
            this.Load += new System.EventHandler(this.FormDataEmprestimo_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private FontAwesome.Sharp.IconButton BtnEncerrar;
        public Guna.UI2.WinForms.Guna2Button BtnCadastrar;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        public Guna.UI2.WinForms.Guna2ComboBox TextSelecionarAluno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        public Guna.UI2.WinForms.Guna2ComboBox TextSelecionarLivro;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label10;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        public RJCodeAdvance.RJControls.RJDatePicker TextDataPrevista;
        public System.Windows.Forms.Label labelInfo;
    }
}