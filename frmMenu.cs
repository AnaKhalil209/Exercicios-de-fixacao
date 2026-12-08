using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadastroCliente
{
    public partial class frmMenu : Form
    {
        //Construtor customizado exigindo o nome do usuário
        public frmMenu(string nomeUsuario)
        {
            InitializeComponent();
            lblMSG.Text = "bem-vindo(a)," + nomeUsuario + "!";
        }

        public frmMenu()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            //Encerramento completo do processo raiz do app
            Application.Exit();
        }

        private void frmMenu_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void trocarUsuárioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Fecha apenas a tela de Menu, voltando para Login
            this.Close();
        }

        private void sairDoSistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Matar todo o processo de aplicação
            Application.Exit();
        }

        private void sobreNósToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Cria uma nova instância da janela sobre Sobre e exibe o novo
            frmSobre telaSobre = new frmSobre();
            telaSobre.ShowDialog();
        }
    }
}
