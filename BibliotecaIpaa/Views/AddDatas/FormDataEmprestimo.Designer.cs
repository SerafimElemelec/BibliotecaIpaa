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
            this.BtnAtualizar = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TextSelecionarAluno = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.TextSelecionarLivro = new Guna.UI2.WinForms.Guna2ComboBox();
            this.TextDataPrevista = new RJCodeAdvance.RJControls.RJDatePicker();
            this.TextDataDevolucao = new RJCodeAdvance.RJControls.RJDatePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.labelId = new System.Windows.Forms.Label();
            this.TextEstado = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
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
            this.BtnCadastrar.Location = new System.Drawing.Point(310, 414);
            this.BtnCadastrar.Name = "BtnCadastrar";
            this.BtnCadastrar.Size = new System.Drawing.Size(133, 45);
            this.BtnCadastrar.TabIndex = 91;
            this.BtnCadastrar.Text = "Adicionar";
            this.BtnCadastrar.Click += new System.EventHandler(this.BtnCadastrar_Click);
            // 
            // BtnAtualizar
            // 
            this.BtnAtualizar.Animated = true;
            this.BtnAtualizar.AnimatedGIF = true;
            this.BtnAtualizar.AutoRoundedCorners = true;
            this.BtnAtualizar.BorderRadius = 21;
            this.BtnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAtualizar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.BtnAtualizar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.BtnAtualizar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.BtnAtualizar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.BtnAtualizar.FillColor = System.Drawing.Color.SeaGreen;
            this.BtnAtualizar.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAtualizar.ForeColor = System.Drawing.Color.White;
            this.BtnAtualizar.Location = new System.Drawing.Point(309, 414);
            this.BtnAtualizar.Name = "BtnAtualizar";
            this.BtnAtualizar.Size = new System.Drawing.Size(133, 45);
            this.BtnAtualizar.TabIndex = 92;
            this.BtnAtualizar.Text = "Editar";
            this.BtnAtualizar.Visible = false;
            this.BtnAtualizar.Click += new System.EventHandler(this.BtnAtualizar_Click);
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.guna2Separator1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.guna2Separator1.Location = new System.Drawing.Point(-2, 392);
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
            this.label8.Location = new System.Drawing.Point(26, 431);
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
            this.TextSelecionarAluno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TextSelecionarAluno.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.TextSelecionarAluno.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextSelecionarAluno.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextSelecionarAluno.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextSelecionarAluno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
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
            this.TextSelecionarLivro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TextSelecionarLivro.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.TextSelecionarLivro.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextSelecionarLivro.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextSelecionarLivro.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextSelecionarLivro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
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
            this.TextDataPrevista.Size = new System.Drawing.Size(200, 35);
            this.TextDataPrevista.SkinColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextDataPrevista.TabIndex = 99;
            this.TextDataPrevista.TextColor = System.Drawing.Color.White;
            // 
            // TextDataDevolucao
            // 
            this.TextDataDevolucao.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.TextDataDevolucao.BorderSize = 0;
            this.TextDataDevolucao.CalendarFont = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextDataDevolucao.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextDataDevolucao.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.TextDataDevolucao.Location = new System.Drawing.Point(243, 250);
            this.TextDataDevolucao.MinimumSize = new System.Drawing.Size(4, 35);
            this.TextDataDevolucao.Name = "TextDataDevolucao";
            this.TextDataDevolucao.Size = new System.Drawing.Size(200, 35);
            this.TextDataDevolucao.SkinColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextDataDevolucao.TabIndex = 100;
            this.TextDataDevolucao.TextColor = System.Drawing.Color.White;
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
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkGray;
            this.label6.Location = new System.Drawing.Point(239, 224);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(169, 21);
            this.label6.TabIndex = 101;
            this.label6.Text = "Data de devolução:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Tomato;
            this.label9.Location = new System.Drawing.Point(405, 226);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(16, 19);
            this.label9.TabIndex = 104;
            this.label9.Text = "*";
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
            // labelId
            // 
            this.labelId.AutoSize = true;
            this.labelId.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelId.ForeColor = System.Drawing.Color.DarkGray;
            this.labelId.Location = new System.Drawing.Point(211, 52);
            this.labelId.Name = "labelId";
            this.labelId.Size = new System.Drawing.Size(26, 21);
            this.labelId.TabIndex = 105;
            this.labelId.Text = "Id";
            // 
            // TextEstado
            // 
            this.TextEstado.BackColor = System.Drawing.Color.Transparent;
            this.TextEstado.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextEstado.BorderRadius = 2;
            this.TextEstado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.TextEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TextEstado.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.TextEstado.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextEstado.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextEstado.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.TextEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.TextEstado.ItemHeight = 30;
            this.TextEstado.Items.AddRange(new object[] {
            "Ativo",
            "Devolvido",
            "Atrasado"});
            this.TextEstado.Location = new System.Drawing.Point(23, 335);
            this.TextEstado.Name = "TextEstado";
            this.TextEstado.Size = new System.Drawing.Size(420, 36);
            this.TextEstado.StartIndex = 0;
            this.TextEstado.TabIndex = 106;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Tomato;
            this.label2.Location = new System.Drawing.Point(86, 313);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(16, 19);
            this.label2.TabIndex = 108;
            this.label2.Text = "*";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.DarkGray;
            this.label11.Location = new System.Drawing.Point(19, 311);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(68, 21);
            this.label11.TabIndex = 107;
            this.label11.Text = "Estado:";
            // 
            // FormDataEmprestimo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(16)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(466, 471);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.TextEstado);
            this.Controls.Add(this.labelId);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.TextDataDevolucao);
            this.Controls.Add(this.TextDataPrevista);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TextSelecionarLivro);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TextSelecionarAluno);
            this.Controls.Add(this.BtnCadastrar);
            this.Controls.Add(this.BtnAtualizar);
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
        public Guna.UI2.WinForms.Guna2Button BtnAtualizar;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        public Guna.UI2.WinForms.Guna2ComboBox TextSelecionarAluno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        public Guna.UI2.WinForms.Guna2ComboBox TextSelecionarLivro;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        public System.Windows.Forms.Label labelId;
        public RJCodeAdvance.RJControls.RJDatePicker TextDataPrevista;
        public RJCodeAdvance.RJControls.RJDatePicker TextDataDevolucao;
        public System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label11;
        public Guna.UI2.WinForms.Guna2ComboBox TextEstado;
    }
}