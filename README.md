# Mzansi Tech Contractors Payroll System

An enterprise-grade, dual-layer payroll architecture engineered for **Mzansi Tech Contractors (Pty) Ltd**. The application automates the end-to-end payroll processing, statutory tax tracking and membership deduction lifecycles for professional South African IT contractors based on a fixed baseline scale of **R950.00 / hour**.

The system enforces a strict **Separation of Concerns (SoC)**, entirely isolating core mathematical business models inside a dedicated logic class library, completely decoupled from the desktop presentation interface.

## 🛠️ System Architecture & Project Blueprint

The solution workspace is organized into three distinct project layers within the root directory:

```text
MzansiTechPayroll/
│
├ MzansiTechPayroll.sln             <-- Visual Studio Central Solution Workspace
│
├ PayrollLogic/                     <-- Class Library (.NET Core Assembly / Business Engine)
│   ├ PayrollLogic.csproj
│   └ PayrollCalculator.cs          <-- Core mathematical rules, constants and floor gates
│
├ PayrollWinForms/                  <-- Windows Forms Presentation GUI Application
│   ├ PayrollWinForms.csproj
│   ├ Form1.cs                      <-- Event controllers and type-parsing safety guards
│   └ Program.cs                    <-- Application execution entry thread config
│
└── PayrollTests/                     <-- Automated Script Verification Suite (MSTest)
    ├ PayrollTests.csproj
    └ CalculatorTests.cs            <-- Explicit unit tests, traits, and context logging
