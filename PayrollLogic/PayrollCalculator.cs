using System;
using System.Collections.Generic;
using System.Text;

namespace PayrollLogic
{
    public class PayrollCalculator
    {
        // Scenario defined constants
        public const double HOURLY_RATE = 950.00;
        public const double UIF_RATE = 0.01;         // 1% Employee contribution
        public const double MEMBERSHIP_RATE = 0.13;  // 13% Membership Fee
        public const double PAYE_TAX_RATE = 0.25;    // 25% Simplified Base Tax
        public const double DEPENDENT_REBATE_RATE = 0.0575; // 5.75% per dependent

        /// <summary>
        /// Calculates Gross Pay of the contractor based on flat rate of R950.00 per hour.
        /// </summary>
        public double CalculateGrossPay(double hoursWorked)
        {
            if (hoursWorked < 0)
                throw new ArgumentException("Hours worked cannot be negative.");

            return hoursWorked * HOURLY_RATE;
        }

        /// <summary>
        /// Calculates the Employee's UIF Contribution which is 1% of Gross Pay.
        /// </summary>
        public double CalculateUIF(double grossPay)
        {
            if (grossPay < 0)
                throw new ArgumentException("Gross pay cannot be negative.");

            return Math.Round(grossPay * UIF_RATE, 2);
        }

        /// <summary>
        /// Calculates the Employee's Membership Fee which is 13% of Gross Pay.
        /// </summary>
        public double CalculateMembershipFee(double grossPay)
        {
            if (grossPay < 0)
                throw new ArgumentException("Gross pay cannot be negative.");

            return Math.Round(grossPay * MEMBERSHIP_RATE, 2);
        }

        /// <summary>
        /// Calculates the Employee's PAYE Tax based on the given Mzansi Tech scenario business formula:
        /// PAYE = (Gross Pay - (Gross Pay * 0.0575 * Dependents)) * 25%
        /// </summary>
        public double CalculatePAYE(double grossPay, int dependents)
        {
            if (grossPay < 0 || dependents < 0)
                throw new ArgumentException("Inputs cannot be negative.");

            // Apply scenario formula directly
            double taxableIncome = grossPay - (grossPay * DEPENDENT_REBATE_RATE * dependents);

            // Defect Prevention: Ensure taxable base reduction doesn't dip tax below R0.00
            if (taxableIncome < 0) return 0.00;

            return Math.Round(taxableIncome * PAYE_TAX_RATE, 2);
        }

        /// <summary>
        /// Evaluates the Employee's net pay by deducting statutory and membership amounts or prices.
        /// </summary>
        public double CalculateNetPay(double grossPay, double uif, double paye, double membership)
        {
            double totalDeductions = uif + paye + membership;

            if (totalDeductions > grossPay) return 0.00;

            return Math.Round(grossPay - totalDeductions, 2);
        }
    }
}