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
    public partial class FormListagem : Form
    {
        public FormListagem()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Todos");
            comboBox1.Items.Add("Brasil");
            comboBox1.Items.Add("Argentina");
            comboBox1.Items.Add("França");
            comboBox1.Items.Add("Alemanha");
            comboBox1.Items.Add("Portugal");

        }


        private void FormListagem_Load(object sender, EventArgs e)


        {
            comboBox1.Items.Add("Todos");
            comboBox1.Items.Add("Brasil");
            comboBox1.Items.Add("Argentina");
            comboBox1.Items.Add("França");
            comboBox1.SelectedIndex = 0;

            foreach (var fig in FigurinhaDados.Album)
            {
                ListViewItem item = new ListViewItem(fig.Nome);
                item.SubItems.Add(fig.Selecao);

                listView1.Items.Add(item);
            }
        }
    }
}





