using System;
using System.Windows.Forms;

namespace CASIANO_IT_201WM_LABACT2_PRELIM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double hours = double.Parse(txtHours.Text);
                double rate = double.Parse(txtRate.Text);
                txtSalary.Text = (hours * rate).ToString("N2");
            }
            catch
            {
                MessageBox.Show("Input valid numbers, boss.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHours.Clear();
            txtRate.Clear();
            txtSalary.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void txtRate_TextChanged(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) => btnCompute_Click(sender, e);
    }
}