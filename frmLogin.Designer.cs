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
            lblNome.Font = new Font("Sitka Banner", 9F);
            lblNome.Location = new Point(13, 46);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(57, 26);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            lblNome.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(84, 43);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(287, 31);
            txtNome.TabIndex = 1;
            // 
            // txtIdade
            // 
            txtIdade.Location = new Point(84, 91);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(287, 31);
            txtIdade.TabIndex = 3;
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.Font = new Font("Sitka Banner", 9F);
            lblIdade.Location = new Point(13, 94);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(55, 26);
            lblIdade.TabIndex = 2;
            lblIdade.Text = "Idade:";
            // 
            // btnCadastrar
            // 
            btnCadastrar.Font = new Font("Sitka Banner", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.Location = new Point(120, 145);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(189, 76);
            btnCadastrar.TabIndex = 4;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(383, 654);
            Controls.Add(btnCadastrar);
            Controls.Add(txtIdade);
            Controls.Add(lblIdade);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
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
