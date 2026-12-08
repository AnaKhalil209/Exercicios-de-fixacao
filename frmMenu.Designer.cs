namespace CadastroCliente
{
    partial class frmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenu));
            btnClientes = new Button();
            btnEstoque = new Button();
            btnSuporte = new Button();
            btnSair = new Button();
            label1 = new Label();
            lblMSG = new Label();
            menuStrip1 = new MenuStrip();
            menuStrip2 = new MenuStrip();
            sistemaToolStripMenuItem = new ToolStripMenuItem();
            trocarUsuárioToolStripMenuItem = new ToolStripMenuItem();
            sairDoSistemaToolStripMenuItem = new ToolStripMenuItem();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            equipamentosToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            sobreNósToolStripMenuItem = new ToolStripMenuItem();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.HotPink;
            btnClientes.Font = new Font("Segoe UI", 14F);
            btnClientes.ForeColor = SystemColors.ActiveCaptionText;
            btnClientes.Location = new Point(73, 235);
            btnClientes.Margin = new Padding(2);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(290, 31);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            // 
            // btnEstoque
            // 
            btnEstoque.BackColor = Color.HotPink;
            btnEstoque.Font = new Font("Segoe UI", 14F);
            btnEstoque.Location = new Point(73, 283);
            btnEstoque.Margin = new Padding(2);
            btnEstoque.Name = "btnEstoque";
            btnEstoque.Size = new Size(290, 31);
            btnEstoque.TabIndex = 1;
            btnEstoque.Text = "Estoque";
            btnEstoque.UseVisualStyleBackColor = false;
            // 
            // btnSuporte
            // 
            btnSuporte.BackColor = Color.HotPink;
            btnSuporte.Font = new Font("Segoe UI", 14F);
            btnSuporte.Location = new Point(73, 334);
            btnSuporte.Margin = new Padding(2);
            btnSuporte.Name = "btnSuporte";
            btnSuporte.Size = new Size(290, 31);
            btnSuporte.TabIndex = 2;
            btnSuporte.Text = "Suporte";
            btnSuporte.UseVisualStyleBackColor = false;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.HotPink;
            btnSair.Font = new Font("Segoe UI", 14F);
            btnSair.Location = new Point(73, 386);
            btnSair.Margin = new Padding(2);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(290, 31);
            btnSair.TabIndex = 3;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.HotPink;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.LightPink;
            label1.Location = new Point(73, 96);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(221, 32);
            label1.TabIndex = 4;
            label1.Text = "Painel de controle";
            // 
            // lblMSG
            // 
            lblMSG.AutoSize = true;
            lblMSG.BackColor = Color.HotPink;
            lblMSG.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMSG.ForeColor = Color.LightPink;
            lblMSG.Location = new Point(73, 157);
            lblMSG.Margin = new Padding(2, 0, 2, 0);
            lblMSG.Name = "lblMSG";
            lblMSG.Size = new Size(167, 32);
            lblMSG.TabIndex = 5;
            lblMSG.Text = "Bem vindo(a)";
            // 
            // menuStrip1
            // 
            menuStrip1.Location = new Point(0, 24);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(804, 24);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            menuStrip2.Items.AddRange(new ToolStripItem[] { sistemaToolStripMenuItem, cadastrosToolStripMenuItem, ajudaToolStripMenuItem });
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(804, 24);
            menuStrip2.TabIndex = 7;
            menuStrip2.Text = "menuStrip2";
            // 
            // sistemaToolStripMenuItem
            // 
            sistemaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { trocarUsuárioToolStripMenuItem, sairDoSistemaToolStripMenuItem });
            sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            sistemaToolStripMenuItem.Size = new Size(60, 20);
            sistemaToolStripMenuItem.Text = "Sistema";
            // 
            // trocarUsuárioToolStripMenuItem
            // 
            trocarUsuárioToolStripMenuItem.Name = "trocarUsuárioToolStripMenuItem";
            trocarUsuárioToolStripMenuItem.Size = new Size(153, 22);
            trocarUsuárioToolStripMenuItem.Text = "Trocar usuário";
            trocarUsuárioToolStripMenuItem.Click += trocarUsuárioToolStripMenuItem_Click;
            // 
            // sairDoSistemaToolStripMenuItem
            // 
            sairDoSistemaToolStripMenuItem.Name = "sairDoSistemaToolStripMenuItem";
            sairDoSistemaToolStripMenuItem.Size = new Size(153, 22);
            sairDoSistemaToolStripMenuItem.Text = "Sair do sistema";
            sairDoSistemaToolStripMenuItem.Click += sairDoSistemaToolStripMenuItem_Click;
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { equipamentosToolStripMenuItem, clientesToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // equipamentosToolStripMenuItem
            // 
            equipamentosToolStripMenuItem.Name = "equipamentosToolStripMenuItem";
            equipamentosToolStripMenuItem.Size = new Size(150, 22);
            equipamentosToolStripMenuItem.Text = "Equipamentos";
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(150, 22);
            clientesToolStripMenuItem.Text = "Clientes";
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sobreNósToolStripMenuItem });
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            ajudaToolStripMenuItem.Size = new Size(50, 20);
            ajudaToolStripMenuItem.Text = "Ajuda";
            // 
            // sobreNósToolStripMenuItem
            // 
            sobreNósToolStripMenuItem.Name = "sobreNósToolStripMenuItem";
            sobreNósToolStripMenuItem.Size = new Size(180, 22);
            sobreNósToolStripMenuItem.Text = "Sobre nós";
            sobreNósToolStripMenuItem.Click += sobreNósToolStripMenuItem_Click;
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(804, 507);
            Controls.Add(lblMSG);
            Controls.Add(label1);
            Controls.Add(btnSair);
            Controls.Add(btnSuporte);
            Controls.Add(btnEstoque);
            Controls.Add(btnClientes);
            Controls.Add(menuStrip1);
            Controls.Add(menuStrip2);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "frmMenu";
            Text = "frmMenu";
            FormClosed += frmMenu_FormClosed;
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClientes;
        private Button btnEstoque;
        private Button btnSuporte;
        private Button btnSair;
        private Label label1;
        private Label lblMSG;
        private MenuStrip menuStrip1;
        private MenuStrip menuStrip2;
        private ToolStripMenuItem sistemaToolStripMenuItem;
        private ToolStripMenuItem trocarUsuárioToolStripMenuItem;
        private ToolStripMenuItem sairDoSistemaToolStripMenuItem;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem equipamentosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem ajudaToolStripMenuItem;
        private ToolStripMenuItem sobreNósToolStripMenuItem;
    }
}