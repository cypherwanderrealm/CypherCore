namespace CypherBankRegistrar
{
    partial class frmAddAccount
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnCancel = new Button();
            btnSave = new Button();
            label9 = new Label();
            txtInitialDeposit = new TextBox();
            label8 = new Label();
            cmbAccountType = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtAddress = new TextBox();
            dtpBirthDate = new DateTimePicker();
            label4 = new Label();
            lblAccountNumber = new Label();
            txtFullname = new TextBox();
            label3 = new Label();
            label2 = new Label();
            txtContactNumber = new TextBox();
            lblPinNumber = new Label();
            label10 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(lblPinNumber);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(btnCancel);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txtInitialDeposit);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(cmbAccountType);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(dtpBirthDate);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(lblAccountNumber);
            groupBox1.Controls.Add(txtFullname);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtContactNumber);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(367, 464);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Details";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(279, 426);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(198, 426);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(6, 385);
            label9.Name = "label9";
            label9.Size = new Size(116, 19);
            label9.TabIndex = 0;
            label9.Tag = "";
            label9.Text = "*Initial Deposit :";
            // 
            // txtInitialDeposit
            // 
            txtInitialDeposit.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtInitialDeposit.Location = new Point(142, 382);
            txtInitialDeposit.MaxLength = 12;
            txtInitialDeposit.Name = "txtInitialDeposit";
            txtInitialDeposit.Size = new Size(212, 27);
            txtInitialDeposit.TabIndex = 6;
            txtInitialDeposit.Text = "10,000.00";
            txtInitialDeposit.TextAlign = HorizontalAlignment.Right;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(174, 366);
            label8.Name = "label8";
            label8.Size = new Size(180, 13);
            label8.TabIndex = 0;
            label8.Tag = "";
            label8.Text = "Note: Minimum deposit is ₱10,000.00";
            // 
            // cmbAccountType
            // 
            cmbAccountType.Font = new Font("Calibri", 12F);
            cmbAccountType.ForeColor = Color.Black;
            cmbAccountType.FormattingEnabled = true;
            cmbAccountType.Items.AddRange(new object[] { "Savings", "Checking" });
            cmbAccountType.Location = new Point(142, 324);
            cmbAccountType.Name = "cmbAccountType";
            cmbAccountType.Size = new Size(212, 27);
            cmbAccountType.TabIndex = 5;
            cmbAccountType.Text = "Select";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(6, 327);
            label7.Name = "label7";
            label7.Size = new Size(103, 19);
            label7.TabIndex = 0;
            label7.Tag = "";
            label7.Text = "*Accout Type :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(6, 294);
            label6.Name = "label6";
            label6.Size = new Size(130, 19);
            label6.TabIndex = 0;
            label6.Tag = "";
            label6.Text = "*Contact Number :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(6, 201);
            label5.Name = "label5";
            label5.Size = new Size(77, 19);
            label5.TabIndex = 0;
            label5.Tag = "";
            label5.Text = "*Address :";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.Location = new Point(142, 198);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.ScrollBars = ScrollBars.Vertical;
            txtAddress.Size = new Size(212, 87);
            txtAddress.TabIndex = 3;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.CalendarFont = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpBirthDate.CustomFormat = "MMMM dd yyyy";
            dtpBirthDate.Format = DateTimePickerFormat.Custom;
            dtpBirthDate.Location = new Point(142, 169);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(212, 23);
            dtpBirthDate.TabIndex = 2;
            dtpBirthDate.Value = new DateTime(2025, 12, 20, 16, 8, 41, 0);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(6, 169);
            label4.Name = "label4";
            label4.Size = new Size(108, 19);
            label4.TabIndex = 0;
            label4.Tag = "";
            label4.Text = "*Date of Birth :";
            // 
            // lblAccountNumber
            // 
            lblAccountNumber.BackColor = Color.White;
            lblAccountNumber.BorderStyle = BorderStyle.Fixed3D;
            lblAccountNumber.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAccountNumber.ForeColor = Color.Black;
            lblAccountNumber.Location = new Point(142, 26);
            lblAccountNumber.Name = "lblAccountNumber";
            lblAccountNumber.Size = new Size(212, 27);
            lblAccountNumber.TabIndex = 0;
            lblAccountNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtFullname
            // 
            txtFullname.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullname.Location = new Point(142, 133);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(212, 27);
            txtFullname.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(6, 136);
            label3.Name = "label3";
            label3.Size = new Size(90, 19);
            label3.TabIndex = 0;
            label3.Tag = "";
            label3.Text = "*Full Name :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(6, 27);
            label2.Name = "label2";
            label2.Size = new Size(124, 19);
            label2.TabIndex = 0;
            label2.Tag = "";
            label2.Text = "Account Number :";
            // 
            // txtContactNumber
            // 
            txtContactNumber.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContactNumber.Location = new Point(142, 291);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.Size = new Size(212, 27);
            txtContactNumber.TabIndex = 4;
            // 
            // lblPinNumber
            // 
            lblPinNumber.BackColor = Color.White;
            lblPinNumber.BorderStyle = BorderStyle.Fixed3D;
            lblPinNumber.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPinNumber.ForeColor = Color.Black;
            lblPinNumber.Location = new Point(142, 62);
            lblPinNumber.Name = "lblPinNumber";
            lblPinNumber.Size = new Size(212, 27);
            lblPinNumber.TabIndex = 0;
            lblPinNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(6, 66);
            label10.Name = "label10";
            label10.Size = new Size(94, 19);
            label10.TabIndex = 11;
            label10.Tag = "";
            label10.Text = "PIN Number :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(134, 117);
            label1.Name = "label1";
            label1.Size = new Size(220, 13);
            label1.TabIndex = 0;
            label1.Tag = "";
            label1.Text = "Note: All fields with an asterisk (*) are required.";
            // 
            // frmAddAccount
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 491);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(280, 129);
            Name = "frmAddAccount";
            StartPosition = FormStartPosition.Manual;
            Text = "frmAddAccount";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        internal Label lblAccountNumber;
        internal TextBox txtFullname;
        internal Label label3;
        internal Label label2;
        internal TextBox txtContactNumber;
        private DateTimePicker dtpBirthDate;
        internal Label label4;
        internal Label label8;
        internal ComboBox cmbAccountType;
        internal Label label7;
        internal Label label6;
        internal Label label5;
        internal TextBox txtAddress;
        private Button btnCancel;
        private Button btnSave;
        internal Label label9;
        internal TextBox txtInitialDeposit;
        internal Label label1;
        internal Label lblPinNumber;
        internal Label label10;
    }
}