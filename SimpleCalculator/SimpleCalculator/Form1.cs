using System;
using System.Globalization;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Simple Calculator";
            if (lblResult != null)
            {
                lblResult.Text = "";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a + b, null);
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a - b, null);
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a * b, null);
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            Calculate((a, b) => a / b, b => Math.Abs(b) < 1e-12 ? "Cannot divide by zero." : null);
        }

        private void Calculate(Func<double, double, double> operation, Func<double, string> validateSecond)
        {
            if (!TryParseInput(txtNum1.Text, out double num1) || !TryParseInput(txtNum2.Text, out double num2))
            {
                ShowError("Please enter valid numbers in both fields.");
                return;
            }

            if (validateSecond != null)
            {
                string validationError = validateSecond(num2);
                if (!string.IsNullOrEmpty(validationError))
                {
                    ShowError(validationError);
                    return;
                }
            }

            double result = operation(num1, num2);
            lblResult.Text = result.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private bool TryParseInput(string text, out double value)
        {
            string normalized = (text ?? string.Empty).Trim().Replace(',', '.');
            return double.TryParse(
                normalized,
                NumberStyles.Float | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out value
            );
        }

        private void ShowError(string message)
        {
            lblResult.Text = "Error";
            MessageBox.Show(message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}