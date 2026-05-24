# Mzansi Tech Contractors Payroll System

**Project Repository:** https://github.com/GamaCodesHQ/MzansiTechPayroll.git

Hello! I am Thandolwenkosi Gama, a Software Engineering student and junior developer. This is my implementation of a desktop payroll tracking application built for **Mzansi Tech Contractors (Pty) Ltd**. 

The system automates payroll lifecycles, statutory tax evaluations and institutional deductions for temporary South African IT contractors based on a fixed baseline scale of **R950.00 / hour**.

---

## Architectural Design & Code Structure

To ensure a clean codebase and make sure the math can be tested in isolation, I designed this solution using a strict **Separation of Concerns (SoC)** model. The core mathematical business formulas live entirely in a decoupled class library project, keeping them completely separate from the desktop user interface.


MzansiTechPayroll/
│
├ MzansiTechPayroll.sln             <-- Central Visual Studio Solution File
│
├ PayrollLogic/                     <-- Class Library (.NET Core Assembly / Logic Layer)
│   ├ PayrollLogic.csproj
│   └ PayrollCalculator.cs          <-- Core formulas, constants, and calculation floor gates
│
├ PayrollWinForms/                  <-- Windows Forms UI Project (Presentation Layer)
│   ├ PayrollWinForms.csproj
│   ├ Form1.cs                      <-- UI event controllers and type-parsing input safety guards
│   └ Program.cs                    <-- Application execution entry configuration
│
└ PayrollTests/                    <<-- Automated Verification Suite (MSTest Layer)
    ├ PayrollTests.csproj
    └ CalculatorTests.cs            <-- Automated unit test scripts, traits, and context logging

## 🇿🇦 Business Rules & SARS Calculation Logic

The backend calculator engine executes calculation paths using fixed scenario thresholds specified by management:

* **Contractor Pay Scale:** Flat hourly rate fixed at R950.00 / hour.
  * *Formula:* `Gross Pay = Hours Worked * 950.00`
* **UIF Deduction:** 1.0% employee statutory contribution matching South African UIF parameters.
  * *Formula:* `UIF = Gross Pay * 0.01`
* **Membership Fee:** 13.0% professional institutional levy deduction.
  * *Formula:* `Membership = Gross Pay * 0.13`
* **PAYE Deduction:** Evaluated using the specified scenario SARS reduction model (5.75% allowance reduction per registered dependent) taxed at a 25.0% base marginal block.
  * *Formula:* `PAYE = (Gross Pay - (Gross Pay * 0.0575 * Number of Dependents)) * 0.25`
* **Net Pay Balance:** Calculated by extracting aggregate deductions from the processed Gross Pay base.
  * *Formula:* `Net Pay = Gross Pay - (UIF + Membership + PAYE)`

---

## Input Validation & Defensive Guardrails

To eliminate calculation corruption and runtime crash exceptions reported in legacy system iterations, I built multiple data validation rules straight into the presentation form layer:

* **Contractor Name Guard:** Enforces non-nullable entries. Empty inputs or spaces are blocked immediately using an `ErrorProvider` visual alert.
* **Hours Worked Validation:** Input text strings must parse cleanly into positive numbers. Negative entries are rejected.
* **Dependents Range Constraint:** Registered dependents must be entered as positive whole numbers. The entry is strictly limited between a floor of 0 and an operational ceiling limit of 10.

---

## 🛠️ Defect Log, Bug Fixing & Retesting

During edge-case boundary testing, I identified and successfully squashed a major logical defect in the calculation engine:

* **Bug Tracker ID:** DF-MR01
* **Symptom:** Passing a low value for hours worked combined with a high dependent offset (e.g., 2 hours worked resulting in R1,900.00 Gross, with 10 dependents) caused the dependent rebate calculation to exceed raw base tax. This resulted in a negative PAYE tax output (-R605.62), which incorrectly increased the worker's Net Pay.
* **Junior Engineer Solution Code Patch:** I implemented a defensive conditional flooring gate wrapper into `CalculatePAYE()` to catch this edge case. If the rebate drops the taxable baseline below zero, the function safely clamps the tax value to 0.00.

double taxableIncome = grossPay - (grossPay * DEPENDENT_REBATE_RATE * dependents);
    if (taxableIncome < 0) return 0.00; // Clamping safety gate floor patch
    return Math.Round(taxableIncome * PAYE_TAX_RATE, 2);
    ```
*   **Retesting & Regression Results:** Re-running the test case handles the parameters correctly and displays PAYE at exactly R0.00. Running the automated test suite proves that no baseline calculations were broken by this code change.

---

## Getting Started & Local Environment Setup

### System Prerequisites
*   **IDE:** Visual Studio 2022 with the **.NET Desktop Development** workload installed.
*   **SDK:** Target framework targets .NET 8.0 or .NET 10.0 runtime libraries.
*   **Localization Precision:** The form code explicitly utilizes the `en-ZA` CultureInfo region format string. This forces currency values to automatically process and print using **South African Rands (ZAR)** formatting regardless of your operating system's local region defaults.

### Running the Project Locally
1.  Clone this repository straight to your workspace machine:
    git clone https://github.com/GamaCodesHQ/MzansiTechPayroll.git
    ```
2.  Open Visual Studio and launch the central workspace solution file: `MzansiTechPayroll.sln`.
3.  Right-click on **`PayrollWinForms`** inside the Solution Explorer pane and select **Set as Startup Project**.
4.  Navigate to the top toolbar menu and select **Build** -> **Rebuild Solution** to resolve dependencies.
5.  Press **F5** to launch the live desktop application layout.

---

## 🧪 Testing Framework Manual

### Running Automated Test Scripts
1.  Navigate to the top menu bar and choose **Test** -> **Test Explorer**.
2.  Click the **Group By** toolbar filter settings icon and select **Traits** / **Category**. This arranges tests cleanly into functional folders based on their `[TestCategory]` decorations.
3.  Click the **Run All** button to execute the suite.
4.  To inspect the explicit trace details generated by the code, click on a test case and launch the blue **Output** hyperlink to review the standard `TestContext` logging strings.
