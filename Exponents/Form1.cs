using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

/**************************************
 * Name: prakash pyakurel
 * Date: 2/8/26
 * Description: A program using user-created method
 *              for the math function Square and Cube
 * Assistance:
 *************************************/

namespace Exponents
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void xGoButton_Click(object sender, EventArgs e)
        {
            
            int number;
            

            if (int.TryParse(xInputTextBox.Text, out number))
            {
                int squared = Square(number);
                int cubed = Cube(number);

                xOutputLabel.Text = "Squared: " + squared + "    Cubed: " + cubed;
            }
            else
            {
                xOutputLabel.Text = "Please enter a valid integer.";
            }
        }

        public int Square(int num)
        {
            return num * num;
        }

        public int Cube(int num)
        {
            return num * num * num;
        }

        private void xResetButton_Click(object sender, EventArgs e)
        {
            xInputTextBox.Text = "";
            xOutputLabel.Text = "";
            xInputTextBox.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void xOutputLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
