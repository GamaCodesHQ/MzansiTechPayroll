using PayrollLogic;
using System;

namespace PayrollWinForms
{
    public partial class MainForm : Form
    {
        // Instantiate our separation-of-logic calculation engine
        private readonly PayrollCalculator _calculator;

        public MainForm()
        {
            InitializeComponent();
            _calculator = new PayrollCalculator();
        }

        /// <summary>
        /// Resets all input boxes and execution output labels to their base placeholder states.
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            // Clear input text boxes
            txtContractorName.Clear();
            txtHoursWorked.Clear();
            txtDependents.Clear();
            

            // Reset currency display fields back to default placeholders
            lblGrossPay.Text = "R0.00";
            lblUIFDeduction.Text = "R0.00";
            lblMembershipFee.Text = "R0.00";
            lblPAYEDeduction.Text = "R0.00";
            lblTotalDeductions.Text = "R0.00";
            lblNetPay.Text = "R0.00";

            // Clean error icons off the display interface
            epErrorProvider.Clear();

            // Position cursor focus safely back to first logical control field
            txtContractorName.Focus();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Handles the main payroll calculation workflow, including strict input validation.
        /// </summary>
        private void btnCalculateNetPay_Click(object sender, EventArgs e)
        {
            // Clear any previous error indicators to refresh validation state
            epErrorProvider.Clear();

            // 1. INPUT VALIDATION RULES (Rubric: Input Validation - 10 Marks)

            // Rule A: Validate Empty Fields
            if (string.IsNullOrWhiteSpace(txtContractorName.Text))
            {
                epErrorProvider.SetError(txtContractorName, "Contractor name cannot be left blank.");
                MessageBox.Show("Validation Error: Please enter a valid contractor name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtContractorName.Focus();
                return;
            }

            // Rule B: Validate Numeric Input & Prevent Negatives for Hours Worked
            if (!double.TryParse(txtHoursWorked.Text, out double hoursWorked))
            {
                epErrorProvider.SetError(txtHoursWorked, "Hours worked must be a valid numeric value.");
                MessageBox.Show("Validation Error: Non-numeric input detected for hours.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtHoursWorked.Focus();
                return;
            }
            if (hoursWorked < 0)
            {
                epErrorProvider.SetError(txtHoursWorked, "Hours worked cannot be negative.");
                MessageBox.Show("Validation Error: Negative values are not permitted for hours.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtHoursWorked.Focus();
                return;
            }

            // Rule C: Validate Numeric Input, Prevent Negatives, and Limit Dependents Range (0–10)
            if (!int.TryParse(txtDependents.Text, out int dependents))
            {
                epErrorProvider.SetError(txtDependents, "Number of dependents must be a valid whole number.");
                MessageBox.Show("Validation Error: Non-numeric input detected for dependents.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDependents.Focus();
                return;
            }
            if (dependents < 0)
            {
                epErrorProvider.SetError(txtDependents, "Dependents cannot be a negative value.");
                MessageBox.Show("Validation Error: Dependents cannot be negative.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDependents.Focus();
                return;
            }
            if (dependents > 10)
            {
                epErrorProvider.SetError(txtDependents, "Dependents cannot exceed the reasonable operational limit of 10.");
                MessageBox.Show("Validation Error: Dependents range must be between 0 and 10.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDependents.Focus();
                return;
            }

            try
            {
                // 2. CORE PAYROLL CALCULATIONS (Rubric: Payroll Calculations - 20 Marks)
                double grossPay = _calculator.CalculateGrossPay(hoursWorked);
                double uifDeduction = _calculator.CalculateUIF(grossPay);
                double membershipFee = _calculator.CalculateMembershipFee(grossPay);
                double payeDeduction = _calculator.CalculatePAYE(grossPay, dependents);

                double totalDeductions = uifDeduction + membershipFee + payeDeduction;
                double netPay = _calculator.CalculateNetPay(grossPay, uifDeduction, payeDeduction, membershipFee);


                // 3. UI DISPLAY UPDATE (Rubric: User Interface Design Output Section Structure)
                // Create a culture specifier for South Africa (English - South Africa)
                System.Globalization.CultureInfo zaCulture = new System.Globalization.CultureInfo("en-ZA");

                // Formatted cleanly to South African Rand (ZAR) currency standard style
                lblGrossPay.Text = grossPay.ToString("C", zaCulture);
                lblUIFDeduction.Text = uifDeduction.ToString("C", zaCulture);
                lblMembershipFee.Text = membershipFee.ToString("C", zaCulture);
                lblPAYEDeduction.Text = payeDeduction.ToString("C", zaCulture);
                lblTotalDeductions.Text = totalDeductions.ToString("C", zaCulture);
                lblNetPay.Text = netPay.ToString("C", zaCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected runtime calculation error occurred: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }


        /// <summary>
        /// Terminates the application instance execution thread safely.
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult response = MessageBox.Show("Are you sure you want to exit the Mzansi Tech Payroll System?",
                                                    "Exit Confirmation",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);
            if (response == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
