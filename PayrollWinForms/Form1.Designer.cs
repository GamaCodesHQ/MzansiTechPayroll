namespace PayrollWinForms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtContractorName = new TextBox();
            txtHoursWorked = new TextBox();
            txtDependents = new TextBox();
            btnCalculateNetPay = new Button();
            btnReset = new Button();
            btnExit = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            lblGrossPay = new Label();
            lblPAYEDeduction = new Label();
            lblUIFDeduction = new Label();
            lblMembershipFee = new Label();
            lblTotalDeductions = new Label();
            lblNetPay = new Label();
            epErrorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)epErrorProvider).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(226, 22);
            label1.Name = "label1";
            label1.Size = new Size(275, 31);
            label1.TabIndex = 0;
            label1.Text = "Mzansi Tech Contractors";
            // 
            // txtContractorName
            // 
            txtContractorName.Location = new Point(226, 85);
            txtContractorName.Name = "txtContractorName";
            txtContractorName.Size = new Size(240, 27);
            txtContractorName.TabIndex = 1;
            // 
            // txtHoursWorked
            // 
            txtHoursWorked.Location = new Point(226, 137);
            txtHoursWorked.Name = "txtHoursWorked";
            txtHoursWorked.Size = new Size(240, 27);
            txtHoursWorked.TabIndex = 2;
            // 
            // txtDependents
            // 
            txtDependents.Location = new Point(226, 188);
            txtDependents.Name = "txtDependents";
            txtDependents.Size = new Size(240, 27);
            txtDependents.TabIndex = 3;
            // 
            // btnCalculateNetPay
            // 
            btnCalculateNetPay.Location = new Point(226, 303);
            btnCalculateNetPay.Name = "btnCalculateNetPay";
            btnCalculateNetPay.Size = new Size(144, 50);
            btnCalculateNetPay.TabIndex = 4;
            btnCalculateNetPay.Text = "Calculate Net Pay";
            btnCalculateNetPay.UseVisualStyleBackColor = true;
            btnCalculateNetPay.Click += btnCalculateNetPay_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(179, 394);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(94, 50);
            btnReset.TabIndex = 5;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(332, 394);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 50);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(53, 85);
            label2.Name = "label2";
            label2.Size = new Size(153, 23);
            label2.TabIndex = 7;
            label2.Text = "Contractor Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(75, 137);
            label3.Name = "label3";
            label3.Size = new Size(131, 23);
            label3.TabIndex = 8;
            label3.Text = "Hours Worked:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(2, 189);
            label4.Name = "label4";
            label4.Size = new Size(204, 23);
            label4.TabIndex = 9;
            label4.Text = "Number of Dependents:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(602, 85);
            label5.Name = "label5";
            label5.Size = new Size(87, 23);
            label5.TabIndex = 16;
            label5.Text = "Gross Pay:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(554, 137);
            label6.Name = "label6";
            label6.Size = new Size(135, 23);
            label6.TabIndex = 17;
            label6.Text = "PAYE Deduction:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(566, 189);
            label7.Name = "label7";
            label7.Size = new Size(123, 23);
            label7.TabIndex = 18;
            label7.Text = "UIF Deduction:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(549, 239);
            label8.Name = "label8";
            label8.Size = new Size(140, 23);
            label8.TabIndex = 19;
            label8.Text = "Membership Fee:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(537, 342);
            label9.Name = "label9";
            label9.Size = new Size(152, 25);
            label9.TabIndex = 20;
            label9.Text = "Total Deduction:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(605, 394);
            label10.Name = "label10";
            label10.Size = new Size(84, 25);
            label10.TabIndex = 21;
            label10.Text = "Net Pay:";
            // 
            // lblGrossPay
            // 
            lblGrossPay.AutoSize = true;
            lblGrossPay.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGrossPay.ForeColor = Color.White;
            lblGrossPay.Location = new Point(752, 85);
            lblGrossPay.Name = "lblGrossPay";
            lblGrossPay.Size = new Size(56, 23);
            lblGrossPay.TabIndex = 22;
            lblGrossPay.Text = "R 0.00";
            // 
            // lblPAYEDeduction
            // 
            lblPAYEDeduction.AutoSize = true;
            lblPAYEDeduction.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPAYEDeduction.ForeColor = Color.White;
            lblPAYEDeduction.Location = new Point(752, 137);
            lblPAYEDeduction.Name = "lblPAYEDeduction";
            lblPAYEDeduction.Size = new Size(56, 23);
            lblPAYEDeduction.TabIndex = 23;
            lblPAYEDeduction.Text = "R 0.00";
            // 
            // lblUIFDeduction
            // 
            lblUIFDeduction.AutoSize = true;
            lblUIFDeduction.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUIFDeduction.ForeColor = Color.White;
            lblUIFDeduction.Location = new Point(752, 189);
            lblUIFDeduction.Name = "lblUIFDeduction";
            lblUIFDeduction.Size = new Size(56, 23);
            lblUIFDeduction.TabIndex = 24;
            lblUIFDeduction.Text = "R 0.00";
            // 
            // lblMembershipFee
            // 
            lblMembershipFee.AutoSize = true;
            lblMembershipFee.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMembershipFee.ForeColor = Color.White;
            lblMembershipFee.Location = new Point(752, 239);
            lblMembershipFee.Name = "lblMembershipFee";
            lblMembershipFee.Size = new Size(56, 23);
            lblMembershipFee.TabIndex = 25;
            lblMembershipFee.Text = "R 0.00";
            // 
            // lblTotalDeductions
            // 
            lblTotalDeductions.AutoSize = true;
            lblTotalDeductions.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalDeductions.ForeColor = Color.White;
            lblTotalDeductions.Location = new Point(752, 342);
            lblTotalDeductions.Name = "lblTotalDeductions";
            lblTotalDeductions.Size = new Size(64, 25);
            lblTotalDeductions.TabIndex = 26;
            lblTotalDeductions.Text = "R 0.00";
            // 
            // lblNetPay
            // 
            lblNetPay.AutoSize = true;
            lblNetPay.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNetPay.ForeColor = Color.White;
            lblNetPay.Location = new Point(752, 394);
            lblNetPay.Name = "lblNetPay";
            lblNetPay.Size = new Size(64, 25);
            lblNetPay.TabIndex = 27;
            lblNetPay.Text = "R 0.00";
            // 
            // epErrorProvider
            // 
            epErrorProvider.ContainerControl = this;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Navy;
            ClientSize = new Size(966, 521);
            Controls.Add(lblNetPay);
            Controls.Add(lblTotalDeductions);
            Controls.Add(lblMembershipFee);
            Controls.Add(lblUIFDeduction);
            Controls.Add(lblPAYEDeduction);
            Controls.Add(lblGrossPay);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnCalculateNetPay);
            Controls.Add(txtDependents);
            Controls.Add(txtHoursWorked);
            Controls.Add(txtContractorName);
            Controls.Add(label1);
            Name = "MainForm";
            Text = "Mzansi Tech Contractors Payroll System";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)epErrorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtContractorName;
        private TextBox txtHoursWorked;
        private TextBox txtDependents;
        private Button btnCalculateNetPay;
        private Button btnReset;
        private Button btnExit;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label lblGrossPay;
        private Label lblPAYEDeduction;
        private Label lblUIFDeduction;
        private Label lblMembershipFee;
        private Label lblTotalDeductions;
        private Label lblNetPay;
        private ErrorProvider epErrorProvider;
    }
}
