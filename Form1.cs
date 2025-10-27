using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1: Form
    {
        Double resultValur = 0;
        string operation = "";
        bool operationProsses = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Number_click(object sender, EventArgs e)
        {

            if ((text_Box.Text == "0") || (operationProsses)){
                text_Box.Clear();
            }
            operationProsses = false;
            Button button = (Button)sender;
            text_Box.Text = text_Box.Text + button.Text;

        }

        private void Operation_click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            operation = button.Text;
            resultValur = Double.Parse(text_Box.Text);
            operationProsses = true;
            
        }

        private void C_Button(object sender, EventArgs e)
        {
            text_Box.Text = "0";
            resultValur = 0;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            text_Box.Text = "0";
        }

        private void Equeal_click(object sender, EventArgs e)
        {
            double secondNumber = double.Parse(text_Box.Text);

            switch (operation)
            {
                case "+":
                    text_Box.Text = (resultValur + secondNumber).ToString();
                    break;

                case "-":
                    text_Box.Text = (resultValur - secondNumber).ToString();
                    break;

                case "*":
                    text_Box.Text = (resultValur * secondNumber).ToString();
                    break;

                case "/":
                    if (secondNumber != 0)
                    {
                        text_Box.Text = (resultValur / secondNumber).ToString();
                    }
                    else
                    {
                        text_Box.Text = "Error: Division by zero";
                    }
                    break;

                default:
                    text_Box.Text = "Unknown operation";
                    break;
            }

        }

        private void dot_button_click(object sender, EventArgs e)
        {
            if (!text_Box.Text.Contains("."))
            {
                text_Box.Text += ".";
            }
        }
    }
}
