using Microsoft.VisualStudio.TestTools.UnitTesting;
using PayrollLogic;
using System;

namespace PayrollTests
{
    [TestClass]
    public class CalculatorTests
    {
        private PayrollCalculator _calculator;
        private TestContext _testContextInstance;

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// Required for TestContext logging integration marks.
        /// </summary>
        public TestContext TestContext
        {
            get => _testContextInstance;
            set => _testContextInstance = value;
        }

        /// <summary>
        /// Instantiates the testing target before every execution block.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            _calculator = new PayrollCalculator();
        }

        [TestMethod]
        [TestCategory("Unit_GrossPay")]
        public void CalculateGrossPay_StandardHoursEntered_ReturnsCorrectRandProduct()
        {
            // Arrange: 40 hours worked * R950.00 base scenario rate = R38,000.00
            double hours = 40.0;
            double expected = 38000.00;

            // Act
            double actual = _calculator.CalculateGrossPay(hours);
            TestContext.WriteLine($"[GROSS PAY TEST] Hours: {hours} | Expected: R{expected} | Actual: R{actual}");

            // Assert
            Assert.AreEqual(expected, actual, 0.001, "Gross Pay mathematical routine failed.");
        }

        [TestMethod]
        [TestCategory("Unit_UIFDeduction")]
        public void CalculateUIF_StandardGrossPay_ReturnsOnePercentContribution()
        {
            // Arrange: R38,000.00 gross pay * 1% UIF statutory rate = R380.00
            double grossPay = 38000.00;
            double expected = 380.00;

            // Act
            double actual = _calculator.CalculateUIF(grossPay);
            TestContext.WriteLine($"[UIF TEST] Gross: R{grossPay} | Expected: R{expected} | Actual: R{actual}");

            // Assert
            Assert.AreEqual(expected, actual, 0.001, "UIF 1% calculation error.");
        }

        [TestMethod]
        [TestCategory("Unit_MembershipFee")]
        public void CalculateMembershipFee_StandardGrossPay_ReturnsThirteenPercentDeduction()
        {
            // Arrange: R38,000.00 gross pay * 13% membership rate = R4,940.00
            double grossPay = 38000.00;
            double expected = 4940.00;

            // Act
            double actual = _calculator.CalculateMembershipFee(grossPay);
            TestContext.WriteLine($"[MEMBERSHIP TEST] Gross: R{grossPay} | Expected: R{expected} | Actual: R{actual}");

            // Assert
            Assert.AreEqual(expected, actual, 0.001, "Membership fee 13% calculation error.");
        }

        [TestMethod]
        [TestCategory("Unit_PAYEDeduction")]
        public void CalculatePAYE_WithValidDependents_AppliesSARSFormulaCorrectly()
        {
            // Arrange: Gross = R38,000.00 | Dependents = 3
            // Formula: (Gross - (Gross * 0.0575 * Dependents)) * 25%
            // Math: (38000 - (38000 * 0.0575 * 3)) * 0.25
            //       (38000 - 6555) * 0.25 = 31445 * 0.25 = R7,861.25
            double grossPay = 38000.00;
            int dependents = 3;
            double expected = 7861.25;

            // Act
            double actual = _calculator.CalculatePAYE(grossPay, dependents);
            TestContext.WriteLine($"[PAYE TEST] Gross: R{grossPay}, Dependents: {dependents} | Expected: R{expected} | Actual: R{actual}");

            // Assert
            Assert.AreEqual(expected, actual, 0.001, "PAYE tax calculation formula implementation mismatch.");
        }

        [TestMethod]
        [TestCategory("Unit_NetPay")]
        public void CalculateNetPay_ValidInputsProvided_DeductsAllComponentsAccurately()
        {
            // Arrange: Net Pay = Gross - UIF - PAYE - Membership
            // Math: 38000.00 - 380.00 - 7861.25 - 4940.00 = R24,818.75
            double grossPay = 38000.00;
            double uif = 380.00;
            double paye = 7861.25;
            double membership = 4940.00;
            double expected = 24818.75;

            // Act
            double actual = _calculator.CalculateNetPay(grossPay, uif, paye, membership);
            TestContext.WriteLine($"[NET PAY TEST] Gross: R{grossPay} | Deductions -> UIF: R{uif}, PAYE: R{paye}, Member: R{membership} | Expected Net: R{expected} | Actual Net: R{actual}");

            // Assert
            Assert.AreEqual(expected, actual, 0.001, "Net Pay balance computation logic failed.");
        }

        [TestMethod]
        [TestCategory("Unit_ValidationSafety")]
        public void CalculateGrossPay_NegativeHoursPassed_ThrowsArgumentException()
        {
            TestContext.WriteLine("[EXCEPTION SAFETY TEST] Executing validation check for negative input bounds using an explicit try-catch wrapper.");

            try
            {
                // Act: This line should throw an error because -5.0 is negative
                _calculator.CalculateGrossPay(-5.0);

                // If the code reaches this next line, it means it DID NOT throw an error. That means the test failed!
                Assert.Fail("The system engine failed to throw an ArgumentException when negative hours were passed.");
            }
            catch (ArgumentException)
            {
                // Assert: The correct exception was thrown! The test passes beautifully.
                TestContext.WriteLine("[SUCCESS] The engine successfully caught and blocked the negative input value.");
            }
        }
    }
}