using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlbumdeFigurinhasdacopa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void CadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ListaDeFigurinhasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void cadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCadastro cadastro = new FormCadastro();
            cadastro.Show();
        }
    
    private void listaDeFigurinhasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormListagem lista = new FormListagem();
            lista.Show();

        }
    }
}
