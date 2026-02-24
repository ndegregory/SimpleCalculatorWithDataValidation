using System;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool IsPresent(TextBox textBox, string name)
        {
            // Checks if the text in the provided TextBox is not empty.
            if (textBox.Text == "")
            {
                // If the TextBox is empty, displays an error message indicating a required field.
                MessageBox.Show($"{name} is a required field.", "Entry Error");
                // Sets the focus to the empty TextBox for immediate user input.
                textBox.Focus();
                // Returns false, indicating that the data is not valid.
                return false;
            }
            // If the TextBox contains text, returns true, indicating the field is present.
            return true;
        }

        private bool IsDecimal(TextBox textBox, string name)
        {
            // If the TextBox contains text, returns true, indicating the field is present.
            try
            {
                Convert.ToDecimal(textBox.Text);
                // If the conversion is successful, returns true, indicating a valid decimal.
                return true;
            }
            catch (FormatException)
            {
                // If the conversion fails (FormatException), displays an error message.
                MessageBox.Show($"{name} must be a valid decimal number.", "Entry Error");
                // Selects all the text in the TextBox for easy correction by the user.
                textBox.SelectAll();
                // Sets the focus back to the TextBox with the invalid input.
                textBox.Focus();
                // Returns false, indicating that the input is not a valid decimal.
                return false;
            }
        }

        private bool IsWithinRange(TextBox textBox, string name, decimal min, decimal max)
        {
            // First, validates if the TextBox has data and if that data is a decimal.
            if (!IsPresent(textBox, name) || !IsDecimal(textBox, name))
                // If either check fails, returns false as the data is not valid for range checking.
                return false;

            // Converts the TextBox text to a decimal value for range comparison.
            decimal value = Convert.ToDecimal(textBox.Text);
            // Checks if the decimal value is outside the specified minimum and maximum range.
            if (value <= min || value >= max)
            {
                // If the value is out of range, displays an error message with the allowed range.
                MessageBox.Show($"{name} must be greater than {min:N0} and less than {max:N0}.", "Entry Error");
                // Selects all the text in the TextBox for easy correction.
                textBox.SelectAll();
                // Sets the focus back to the TextBox with the out-of-range value.
                textBox.Focus();
                // Returns false, indicating that the value is not within the valid range.
                return false;
            }
            // If the value is within the specified range, returns true.
            return true;
        }

        private bool IsOperator(TextBox textBox)
        {
            // Checks if the operator TextBox has data.
            if (!IsPresent(textBox, "Operator"))
                // If the operator TextBox is empty, returns false.
                return false;

            // Retrieves the operator value from the TextBox.
            string operatorValue = textBox.Text;
            // Checks if the entered operator is one of the valid arithmetic operators.
            if (operatorValue == "+" || operatorValue == "-" || operatorValue == "*" || operatorValue == "/")
            {
                // If the operator is valid, returns true.
                return true;
            }
            else
            {
                // If the operator is not valid, displays an error message.
                MessageBox.Show("Operator must be +, -, *, or /.", "Entry Error");
                // Selects all the text in the operator TextBox for correction.
                textBox.SelectAll();
                // Sets the focus back to the operator TextBox.
                textBox.Focus();
                // Returns false, indicating an invalid operator.
                return false;
            }
        }

        private bool IsValidData()
        {
            // This method aggregates the validation checks for all input fields.
            return
                // Checks if the first operand is present, is a decimal, and is within the defined range.
                IsWithinRange(txtOperand1, "Operand 1", 0, 1000000) &&
                // Checks if the second operand is present, is a decimal, and is within the defined range.
                IsWithinRange(txtOperand2, "Operand 2", 0, 1000000) &&
                // Checks if the operator is present and is one of the allowed operators.
                IsOperator(txtOperator);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Event handler for the "Calculate" button click.
            try
            {
                // Calls IsValidData to ensure all input fields contain valid data.
                if (IsValidData())
                {
                    // If the data is valid, retrieves the first operand and converts it to a decimal.
                    decimal operand1 = Convert.ToDecimal(txtOperand1.Text);
                    // Retrieves the operator.
                    string operator1 = txtOperator.Text;
                    // Retrieves the second operand and converts it to a decimal.
                    decimal operand2 = Convert.ToDecimal(txtOperand2.Text);
                    // Calls the Calculate method to perform the operation.
                    decimal result = Calculate(operand1, operator1, operand2);

                    // Rounds the result to four decimal places for display.
                    result = Math.Round(result, 4);
                    // Updates the result TextBox with the calculated value.
                    this.txtResult.Text = result.ToString();
                    // Sets the focus back to the first operand TextBox for the next calculation.
                    txtOperand1.Focus();
                }
                // If IsValidData returns false, the subsequent calculation steps are skipped.
            }
            catch (Exception ex)
            {
                // Catches any unexpected exceptions that might occur during the process.
                MessageBox.Show(ex.Message + "\n\n" +
                    ex.GetType().ToString() + "\n" +
                    ex.StackTrace, "Exception");
            }
        }

        private decimal Calculate(decimal operand1, string operator1,
            decimal operand2)
        {
            // Performs the arithmetic calculation based on the provided operator.
            decimal result = 0;
            if (operator1 == "+")
                result = operand1 + operand2; // Addition.
            else if (operator1 == "-")
                result = operand1 - operand2; // Subtraction.
            else if (operator1 == "*")
                result = operand1 * operand2; // Multiplication.
            else if (operator1 == "/")
            {
                // Checks for division by zero before performing the operation.
                if (operand2 == 0)
                {
                    // If the second operand is zero, throws a DivideByZeroException.
                    throw new DivideByZeroException("Cannot divide by zero.");
                }
                result = operand1 / operand2;
            }
            // Returns the calculated result.
            return result;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Event handler for the "Exit" button click. Closes the current form.
            this.Close();
        }

        private void ClearResult(object sender, EventArgs e)
        {
            // Event handler for an event to clear the result TextBox. Sets its Text property to an empty string.
            this.txtResult.Text = "";
        }
    }
}