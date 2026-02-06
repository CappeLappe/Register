namespace Register
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Casper The Great" && textBox2.Text == "1706")
            {
                Form2 R1 = new Form2();
                R1.Show();
                Form1 F1 = new Form1();
                F1.Close();
            }
            else if (textBox1.Text == "Oskar III Lans" && textBox2.Text == "1752")
            {
                Form2 R1 = new Form2();
                R1.Show();
                Form1 F1 = new Form1();
                F1.Close();
            }
            else if (textBox1.Text == "Programer Felix" && textBox2.Text == "5")
            {
                Form2 R1 = new Form2();
                R1.Show();
                Form1 F1 = new Form1();
                F1.Close();
            }
            else
            {
                MessageBox.Show("Invalid username. Please try again.");
            }
        }
    }
}
