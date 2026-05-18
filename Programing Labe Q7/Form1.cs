using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programing_Labe_Q7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {

            textBox_Amount.Clear();
            textBox_principal.Clear();
            textBox_Profit.Clear();
            textBox_rate.Clear();
            textBox_time.Clear();
            
            radioButton_FixedDeposit.Checked = false;
            radioButton_RecurringDeposit.Checked = false;

            checkBox_SeniorCitizen.Checked = false;
            
        }

        private void button_Calculate_Click(object sender, EventArgs e)
        {
            try
            {


                double rate = 0;
                double time = double.Parse(textBox_time.Text);
                double principal = double.Parse(textBox_principal.Text);


                if (radioButton_FixedDeposit.Checked == true || radioButton_RecurringDeposit.Checked == true)
                {


                    if (radioButton_FixedDeposit.Checked)
                    {
                        if (time <= 1) rate = 10;
                        if (time > 1 && time <= 5) rate = 12;
                        if (time > 5) rate = 15;

                        // textBox_Profit.Text = "aaa";
                    }
                    else if (radioButton_RecurringDeposit.Checked)
                    {
                        if (time <= 2) rate = 11;
                        if (time > 2 && time <= 7) rate = 12;
                        if (time > 7) rate = 15;

                    }

                    if (checkBox_SeniorCitizen.Checked == true) rate = rate + 2;
                    
                    textBox_rate.Text = rate.ToString() + "%";

                    double profit = ((principal * rate * time) / 100);

                    textBox_Profit.Text = profit.ToString("N2")+" SAR";
                    textBox_Amount.Text = (principal + profit).ToString("N2")+" SAR";
                }
                else MessageBox.Show("Select Account Type");
                /*
                double profit = ((principal * rate * time) / 100);
                textBox_Profit.Text = profit.ToString();
                textBox_Amount.Text = (principal + profit).ToString();
                */
            }
            catch (FormatException) {
                MessageBox.Show("Input string was not in a correct format");
            }


        }
    }
}
