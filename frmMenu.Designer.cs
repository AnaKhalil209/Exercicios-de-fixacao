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
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.Lime;
            btnClientes.Font = new Font("Segoe UI", 14F);
            btnClientes.ForeColor = SystemColors.ActiveCaptionText;
            btnClientes.Location = new Point(57, 212);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(415, 51);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            // 
            // btnEstoque
            // 
            btnEstoque.BackColor = Color.Yellow;
            btnEstoque.Font = new Font("Segoe UI", 14F);
            btnEstoque.Location = new Point(57, 269);
            btnEstoque.Name = "btnEstoque";
            btnEstoque.Size = new Size(415, 51);
            btnEstoque.TabIndex = 1;
            btnEstoque.Text = "Estoque";
            btnEstoque.UseVisualStyleBackColor = false;
            // 
            // btnSuporte
            // 
            btnSuporte.Font = new Font("Segoe UI", 14F);
            btnSuporte.Location = new Point(57, 326);
            btnSuporte.Name = "btnSuporte";
            btnSuporte.Size = new Size(415, 51);
            btnSuporte.TabIndex = 2;
            btnSuporte.Text = "Suporte";
            btnSuporte.UseVisualStyleBackColor = true;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.Cyan;
            btnSair.Font = new Font("Segoe UI", 14F);
            btnSair.Location = new Point(57, 383);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(415, 51);
            btnSair.TabIndex = 3;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Yellow;
            label1.Location = new Point(105, 41);
            label1.Name = "label1";
            label1.Size = new Size(322, 48);
            label1.TabIndex = 4;
            label1.Text = "Painel de controle";
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(533, 561);
            Controls.Add(label1);
            Controls.Add(btnSair);
            Controls.Add(btnSuporte);
            Controls.Add(btnEstoque);
            Controls.Add(btnClientes);
            Name = "frmMenu";
            Text = "frmMenu";
            FormClosed += frmMenu_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClientes;
        private Button btnEstoque;
        private Button btnSuporte;
        private Button btnSair;
        private Label label1;
    }
}