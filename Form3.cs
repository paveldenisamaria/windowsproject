using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace windowsproject
{
    public partial class Form3 : Form
    {

        public Offer Offer;
        public Form3()
        {
            InitializeComponent();
            Offer = new Offer();
        }

        public Form3(int amount, string item)
        {
            InitializeComponent();
            Offer = new Offer(amount, item);
            textBox1.Text = item;
            textBox2.Text = amount.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox2.Text, out int amount) || string.IsNullOrWhiteSpace(textBox1.Text) )
            {
                MessageBox.Show("Try again.");
                return;
            }

            Offer = new Offer(amount, textBox1.Text);
            this.DialogResult = DialogResult.OK;
        }
    }
}
