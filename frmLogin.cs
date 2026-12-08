namespace CadastroCliente
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Verificar se o campo txtNome está vazio ou só com espaços
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                //Alerta para o usuário
                MessageBox.Show("Ô SUA ANTA, PREENCHE ESSE CAMPO DE NOME, PÔ!", "ATENÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo
                txtNome.Clear();

                //Focar no erro do animal
                txtNome.Focus();

                //Parar a execução
                return;
            }
            //Verificar se o campo txtIdade está vazio ou só com espaços
            if (string.IsNullOrWhiteSpace(txtIdade.Text))
            {
                //Alerta para o usuário
                MessageBox.Show("Ô SUA ANTA, PREENCHE ESSE CAMPO DE IDADE, PÔ!", "ATENÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                //Limpar o campo
                txtIdade.Clear();

                //Focar no erro do animal
                txtIdade.Focus();

                //Parar a execução
                return;
            }
            else
            {
                //Esconder a tela de login da visão do usuário
                this.Hide();

                //Instanciar e exibir a tela do menu para o usuário
                frmMenu dashboard = new frmMenu();
                dashboard.Show();
            }
            }
            

    }
}
