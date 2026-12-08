namespace CadastroCliente
{
    partial class frmSobre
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
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Haettenschweiler", 30F);
            label1.Location = new Point(118, 144);
            label1.Name = "label1";
            label1.Size = new Size(272, 42);
            label1.TabIndex = 0;
            label1.Text = "Sunny Entertainment";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Monotype Corsiva", 15F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(159, 213);
            label2.Name = "label2";
            label2.Size = new Size(174, 24);
            label2.TabIndex = 1;
            label2.Text = "onde sonhos se realizam";
            // 
            // button1
            // 
            button1.BackColor = Color.LavenderBlush;
            button1.Font = new Font("Segoe UI", 15F);
            button1.Location = new Point(203, 263);
            button1.Name = "button1";
            button1.Size = new Size(86, 36);
            button1.TabIndex = 2;
            button1.Text = "Sair";
            button1.UseVisualStyleBackColor = false;
            button1.Click += this.button1_Click;
            // 
            // frmSobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._5191ff07a0c90edc54b2ec8554996108;
            ClientSize = new Size(509, 554);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmSobre";
            Text = "frmSobre";
            Load += frmSobre_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button button1;
    }
}