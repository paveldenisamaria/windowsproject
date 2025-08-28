using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace windowsproject
{
    public partial class Form2 : Form
    {

        public Bidder Bidder;
        public string BidderName { get; set; }
        public int BidderAge { get; set; }
        public int BidderId { get; set; }


        public Form2()
        {
            InitializeComponent();
            textBox1.DataBindings.Add("Text", this, "BidderName", true, DataSourceUpdateMode.OnPropertyChanged);
            textBox2.DataBindings.Add("Text", this, "BidderAge", true, DataSourceUpdateMode.OnPropertyChanged);
            textBox3.DataBindings.Add("Text", this, "BidderId", true, DataSourceUpdateMode.OnPropertyChanged);


            textBox2.TextChanged += textBox2_TextChanged;
            Bidder = new Bidder();

            
        }


        public Form2(string name, int age, int id)
        {
            InitializeComponent();
            Bidder = new Bidder(name, age, id);
            textBox1.Text = name;
            textBox2.Text = age.ToString();
            textBox3.Text = id.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || !int.TryParse(textBox2.Text, out int age) || !int.TryParse(textBox3.Text,out int id))
            {
                MessageBox.Show("Try again.");
                return;
            }

            Bidder = new Bidder(textBox1.Text,age, id);
            this.DialogResult = DialogResult.OK;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        private List<Bidder> bidders = new List<Bidder>();
        private void AddBidder(int age)
        {
            bidders.Add(new Bidder("", age, 0));
            Invalidate(); // Trigger repaint to update the chart
        }
    }
}
