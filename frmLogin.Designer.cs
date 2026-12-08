namespace CadastroCliente
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblNome = new Label();
            txtNome = new TextBox();
            txtIdade = new TextBox();
            lblIdade = new Label();
            btnCadastrar = new Button();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.BackColor = Color.HotPink;
            lblNome.Font = new Font("Sitka Banner", 15F);
            lblNome.Location = new Point(41, 142);
            lblNome.Margin = new Padding(2, 0, 2, 0);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(63, 29);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            lblNome.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtNome
            // 
            txtNome.BackColor = Color.LavenderBlush;
            txtNome.Font = new Font("Segoe UI", 12F);
            txtNome.Location = new Point(133, 142);
            txtNome.Margin = new Padding(2);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(167, 29);
            txtNome.TabIndex = 1;
            // 
            // txtIdade
            // 
            txtIdade.BackColor = Color.LavenderBlush;
            txtIdade.Font = new Font("Segoe UI", 12F);
            txtIdade.Location = new Point(133, 219);
            txtIdade.Margin = new Padding(2);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(167, 29);
            txtIdade.TabIndex = 3;
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.BackColor = Color.HotPink;
            lblIdade.Font = new Font("Sitka Banner", 15F);
            lblIdade.Location = new Point(43, 219);
            lblIdade.Margin = new Padding(2, 0, 2, 0);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(61, 29);
            lblIdade.TabIndex = 2;
            lblIdade.Text = "Idade:";
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.HotPink;
            btnCadastrar.Font = new Font("Sitka Banner", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.ForeColor = Color.Yellow;
            btnCadastrar.Location = new Point(133, 279);
            btnCadastrar.Margin = new Padding(2);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(167, 45);
            btnCadastrar.TabIndex = 4;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(649, 421);
            Controls.Add(btnCadastrar);
            Controls.Add(txtIdade);
            Controls.Add(lblIdade);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private TextBox txtNome;
        private TextBox txtIdade;
        private Label lblIdade;
        private Button btnCadastrar;
    }
}
