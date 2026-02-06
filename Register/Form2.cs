using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Register
{
    public partial class Form2 : Form
    {
        public string[] T1 = new string[]
                {
                "Marshal *-*-*-*-*",
                "Captain *-*-*-*",
                "Commander *-*-*",
                "Field Officer *-*",
                "Infanry *"
                };
        public string[] L1 = new string[]
                {
                "Casper",
                "Oskar III"
                };
        public string[] L2 = new string[]
                {
                "Jack Partos",
                "Felix",
                };
        public string[] L3 = new string[]
                {
                "Liam",
                "Elwin"
                };
        public string[] L4 = new string[]
                {
                "Adnan",
                "Alvin"
                };
        public Form2()
        {
            InitializeComponent();
            for (int i = 0; i < T1.GetLength(0); i++)
            {
               
                if (textBox9.Text == "Marshals *-*-*-*-*")
                {
                    listBox1.Items.Add(L1[i]);
                }
                else if (textBox9.Text == "Commanders *-*-*")
                {
                    listBox1.Items.Add(L2[i]);
                }
                else if (textBox9.Text ==  "Officers *-*")
                {
                    listBox1.Items.Add(L3[i]);
                }
                else if (textBox9.Text == "Infanry *")
                {
                    listBox1.Items.Add(L4[i]);
                }
                else if (textBox9.Text == "Captains *-*-*-*")
                {
                    listBox1.Items.Add(L1[i]);
                }
            }
            for (int i = 0; i < T1.GetLength(0); i++)
            {
                listBox2.Items.Add(T1[i]);
            }

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox9.Text = listBox2.SelectedItem.ToString();
            for (int i = 0; i < T1.GetLength(0); i++)
            {
                if (textBox9.Text == "Marshals *-*-*-*-*")
                {
                    listBox1.Items.Add(L1[i]);
                }
                else if (textBox9.Text == "Commanders *-*-*")
                {
                    listBox1.Items.Add(L2[i]);
                }
                else if (textBox9.Text == "Officers *-*")
                {
                    listBox1.Items.Add(L3[i]);
                }
                else if (textBox9.Text == "Infanry *")
                {
                    listBox1.Items.Add(L4[i]);
                }
                else if (textBox9.Text == "Captains *-*-*-*")
                {
                    listBox1.Items.Add(L1[i]);
                }
            }
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Text = listBox1.SelectedItem.ToString();
            if (textBox1.Text == "Casper")
            {
                textBox2.Text = "Marshal *-*-*-*-*";
                textBox3.Text = "56";
                textBox4.Text = "Since start";
                textBox5.Text = "239";
                textBox6.Text = "5";
                textBox7.Text = "1302";
                textBox8.Text = "UnKnown";
            }
            else if (textBox1.Text == "Oskar III")
            {
                textBox2.Text = "Captain *-*-*-*";
                textBox3.Text = "27";
                textBox4.Text = "5 years";
                textBox5.Text = "136";
                textBox6.Text = "4";
                textBox7.Text = "3363";
                textBox8.Text = "MIA";
            }
            else if (textBox1.Text == "Felix")
            {
                textBox2.Text = "Field Officer *-*";
                textBox3.Text = "27";
                textBox4.Text = "2 years";
                textBox5.Text = "74";
                textBox6.Text = "3";
                textBox7.Text = "0";
                textBox8.Text = "In service";
            }
            else if (textBox1.Text == "Elwin")
            {
                textBox2.Text = "Corpal **";
            }
            else if (textBox1.Text == "Adnan")
            {
                textBox2.Text = "Bombsquad *";
            }
            else if (textBox1.Text == "Alvin")
            {
                textBox2.Text = "Gooner *";
            }
            else if (textBox1.Text == "Liam")
            {
                textBox2.Text = "Field Commander *-*";
            }
            else if (textBox1.Text == "Jack Partos")
            {
                textBox2.Text = "Commander *-*-*";
                textBox3.Text = "153";
                textBox4.Text = "6 years";
                textBox5.Text = "42";
                textBox6.Text = "5";
                textBox7.Text = "24";
                textBox8.Text = "WIA";
            }
            else
            {
                textBox2.Text = "UnKnown";
                textBox3.Text = "UnKnown";
                textBox4.Text = "UnKnown";
                textBox5.Text = "UnKnown";
                textBox6.Text = "UnKnown";
                textBox7.Text = "UnKnown";
                textBox8.Text = "UnKnown";
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

