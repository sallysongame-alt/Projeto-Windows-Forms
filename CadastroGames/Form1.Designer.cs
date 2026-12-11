namespace CadastroGames
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.NomeJogo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CategoriaBox = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.PlataformaBox = new System.Windows.Forms.ComboBox();
            this.ConfirmarCadastro = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.arquivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOnfirmarInscriçãoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.excluirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exibirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inscriçõesConfirmadasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.incriçõesCanceladasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button2 = new System.Windows.Forms.Button();
            this.Logo = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Logo)).BeginInit();
            this.SuspendLayout();
            // 
            // NomeJogo
            // 
            this.NomeJogo.Location = new System.Drawing.Point(465, 124);
            this.NomeJogo.Name = "NomeJogo";
            this.NomeJogo.Size = new System.Drawing.Size(184, 26);
            this.NomeJogo.TabIndex = 0;
            this.NomeJogo.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(331, 127);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nome do Jogo:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(305, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(384, 42);
            this.label2.TabIndex = 2;
            this.label2.Text = "CADASTRO DE JOGOS";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(331, 175);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Categoria:";
            // 
            // CategoriaBox
            // 
            this.CategoriaBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CategoriaBox.FormattingEnabled = true;
            this.CategoriaBox.Items.AddRange(new object[] {
            "FPS",
            "MOBA",
            "Esportes",
            "Fighting Games",
            "Corrida",
            "Puzzle"});
            this.CategoriaBox.Location = new System.Drawing.Point(465, 172);
            this.CategoriaBox.Name = "CategoriaBox";
            this.CategoriaBox.Size = new System.Drawing.Size(184, 28);
            this.CategoriaBox.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(331, 218);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Plataforma:";
            // 
            // PlataformaBox
            // 
            this.PlataformaBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.PlataformaBox.FormattingEnabled = true;
            this.PlataformaBox.Items.AddRange(new object[] {
            "PC",
            "Celular",
            "Console"});
            this.PlataformaBox.Location = new System.Drawing.Point(465, 218);
            this.PlataformaBox.Name = "PlataformaBox";
            this.PlataformaBox.Size = new System.Drawing.Size(184, 28);
            this.PlataformaBox.TabIndex = 6;
            // 
            // ConfirmarCadastro
            // 
            this.ConfirmarCadastro.Location = new System.Drawing.Point(335, 302);
            this.ConfirmarCadastro.Name = "ConfirmarCadastro";
            this.ConfirmarCadastro.Size = new System.Drawing.Size(122, 43);
            this.ConfirmarCadastro.TabIndex = 7;
            this.ConfirmarCadastro.Text = "Confirmar";
            this.ConfirmarCadastro.UseVisualStyleBackColor = true;
            this.ConfirmarCadastro.Click += new System.EventHandler(this.ConfirmarCadastro_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(244, 36);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(243, 32);
            this.toolStripMenuItem1.Text = "toolStripMenuItem1";
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.arquivoToolStripMenuItem,
            this.exibirToolStripMenuItem,
            this.sairToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1011, 33);
            this.menuStrip1.TabIndex = 9;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // arquivoToolStripMenuItem
            // 
            this.arquivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cOnfirmarInscriçãoToolStripMenuItem,
            this.editarToolStripMenuItem,
            this.excluirToolStripMenuItem});
            this.arquivoToolStripMenuItem.Name = "arquivoToolStripMenuItem";
            this.arquivoToolStripMenuItem.Size = new System.Drawing.Size(91, 29);
            this.arquivoToolStripMenuItem.Text = "Arquivo";
            // 
            // cOnfirmarInscriçãoToolStripMenuItem
            // 
            this.cOnfirmarInscriçãoToolStripMenuItem.Name = "cOnfirmarInscriçãoToolStripMenuItem";
            this.cOnfirmarInscriçãoToolStripMenuItem.Size = new System.Drawing.Size(267, 34);
            this.cOnfirmarInscriçãoToolStripMenuItem.Text = "Confirmar Inscrição";
            this.cOnfirmarInscriçãoToolStripMenuItem.Click += new System.EventHandler(this.cOnfirmarInscriçãoToolStripMenuItem_Click);
            // 
            // editarToolStripMenuItem
            // 
            this.editarToolStripMenuItem.Name = "editarToolStripMenuItem";
            this.editarToolStripMenuItem.Size = new System.Drawing.Size(267, 34);
            this.editarToolStripMenuItem.Text = "Editar";
            this.editarToolStripMenuItem.Click += new System.EventHandler(this.editarToolStripMenuItem_Click);
            // 
            // excluirToolStripMenuItem
            // 
            this.excluirToolStripMenuItem.Name = "excluirToolStripMenuItem";
            this.excluirToolStripMenuItem.Size = new System.Drawing.Size(267, 34);
            this.excluirToolStripMenuItem.Text = "Excluir";
            this.excluirToolStripMenuItem.Click += new System.EventHandler(this.excluirToolStripMenuItem_Click);
            // 
            // exibirToolStripMenuItem
            // 
            this.exibirToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.inscriçõesConfirmadasToolStripMenuItem,
            this.incriçõesCanceladasToolStripMenuItem});
            this.exibirToolStripMenuItem.Name = "exibirToolStripMenuItem";
            this.exibirToolStripMenuItem.Size = new System.Drawing.Size(70, 29);
            this.exibirToolStripMenuItem.Text = "Exibir";
            // 
            // inscriçõesConfirmadasToolStripMenuItem
            // 
            this.inscriçõesConfirmadasToolStripMenuItem.Name = "inscriçõesConfirmadasToolStripMenuItem";
            this.inscriçõesConfirmadasToolStripMenuItem.Size = new System.Drawing.Size(297, 34);
            this.inscriçõesConfirmadasToolStripMenuItem.Text = "Inscrições Confirmadas";
            this.inscriçõesConfirmadasToolStripMenuItem.Click += new System.EventHandler(this.inscriçõesConfirmadasToolStripMenuItem_Click);
            // 
            // incriçõesCanceladasToolStripMenuItem
            // 
            this.incriçõesCanceladasToolStripMenuItem.Name = "incriçõesCanceladasToolStripMenuItem";
            this.incriçõesCanceladasToolStripMenuItem.Size = new System.Drawing.Size(297, 34);
            this.incriçõesCanceladasToolStripMenuItem.Text = "Incrições Canceladas";
            this.incriçõesCanceladasToolStripMenuItem.Click += new System.EventHandler(this.incriçõesCanceladasToolStripMenuItem_Click);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(57, 29);
            this.sairToolStripMenuItem.Text = "Sair";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(583, 302);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(122, 43);
            this.button2.TabIndex = 11;
            this.button2.Text = "Cancelar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Logo
            // 
            this.Logo.Image = global::CadastroGames.Properties.Resources.Gemini_Generated_Image_8zaur78zaur78zau;
            this.Logo.Location = new System.Drawing.Point(12, 67);
            this.Logo.Name = "Logo";
            this.Logo.Size = new System.Drawing.Size(278, 278);
            this.Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Logo.TabIndex = 12;
            this.Logo.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.ClientSize = new System.Drawing.Size(1011, 572);
            this.Controls.Add(this.Logo);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.ConfirmarCadastro);
            this.Controls.Add(this.PlataformaBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.CategoriaBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.NomeJogo);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox NomeJogo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox CategoriaBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox PlataformaBox;
        private System.Windows.Forms.Button ConfirmarCadastro;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem arquivoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOnfirmarInscriçãoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exibirToolStripMenuItem;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ToolStripMenuItem editarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem excluirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inscriçõesConfirmadasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem incriçõesCanceladasToolStripMenuItem;
        private System.Windows.Forms.PictureBox Logo;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
    }
}

