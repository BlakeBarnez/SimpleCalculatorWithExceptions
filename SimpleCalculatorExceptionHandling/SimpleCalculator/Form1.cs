using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {


                decimal operand1 = Convert.ToDecimal(txtOperand1.Text);
                string operator1 = txtOperator.Text;
                decimal operand2 = Convert.ToDecimal(txtOperand2.Text);
                decimal result = Calculate(operand1, operator1, operand2);

                result = Math.Round(result, 4);
                this.txtResult.Text = result.ToString();
                txtOperand1.Focus();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(
            $"Invalid input. Please enter numeric values.\n\n{ex.GetType().Name}\n{ex.Message}\n\n{ex.StackTrace}", "Entry Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
            }
            catch (OverflowException ex)
            {
                MessageBox.Show(
            $"The number is too large or too small.\n\n{ex.GetType().Name}\n{ex.Message}\n\n{ex.StackTrace}", "Entry Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(
            $"Divide-by-zero error. Please enter a non-zero value for operand 2.\n\n{ex.GetType().Name}\n{ex.Message}\n\n{ex.StackTrace}", "Entry Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
            $"An unexpected error occurred.\n\n{ex.GetType().Name}\n{ex.Message}\n\n{ex.StackTrace}",
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
            }
        }

        private decimal Calculate(decimal operand1, string operator1,
            decimal operand2)
        {
            decimal result = 0;
            if (operator1 == "+")
                result = operand1 + operand2;
            else if (operator1 == "-")
                result = operand1 - operand2;
            else if (operator1 == "*")
                result = operand1 * operand2;
            else if (operator1 == "/")
                result = operand1 / operand2;
            return result;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearResult(object sender, EventArgs e)
        {
            this.txtResult.Text = "";
        }
    }
}
