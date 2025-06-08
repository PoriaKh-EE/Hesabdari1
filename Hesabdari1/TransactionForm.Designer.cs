namespace Hesabdari1
{
    partial class TransactionForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblAmount = new Label();
            txtAmount = new TextBox();
            lblCurrency = new Label();
            cmbCurrency = new ComboBox();
            lblType = new Label();
            cmbType = new ComboBox();
            lblDesc = new Label();
            txtDesc = new TextBox();
            lblDate = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            txtDay = new TextBox();
            txtYear = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtMonth = new TextBox();
            checkDone = new CheckBox();
            SuspendLayout();
            // 
            // lblAmount
            // 
            lblAmount.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            lblAmount.Location = new Point(30, 30);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(100, 30);
            lblAmount.TabIndex = 0;
            lblAmount.Text = "مبلغ:";
            lblAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            txtAmount.Location = new Point(140, 27);
            txtAmount.Name = "txtAmount";
            txtAmount.RightToLeft = RightToLeft.No;
            txtAmount.Size = new Size(280, 33);
            txtAmount.TabIndex = 1;
            txtAmount.KeyPress += txtAmount_KeyPress;
            txtAmount.Leave += txtAmount_Leave;
            // 
            // lblCurrency
            // 
            lblCurrency.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            lblCurrency.Location = new Point(30, 71);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(100, 30);
            lblCurrency.TabIndex = 2;
            lblCurrency.Text = "ارز:";
            lblCurrency.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbCurrency
            // 
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            cmbCurrency.Items.AddRange(new object[] { "تومان", "دلار", "طلا" });
            cmbCurrency.Location = new Point(140, 66);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(280, 34);
            cmbCurrency.TabIndex = 3;
            cmbCurrency.SelectedIndexChanged += cmbCurrency_SelectedIndexChanged;
            // 
            // lblType
            // 
            lblType.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            lblType.Location = new Point(30, 111);
            lblType.Name = "lblType";
            lblType.Size = new Size(100, 30);
            lblType.TabIndex = 4;
            lblType.Text = "نوع تراکنش:";
            lblType.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            cmbType.Items.AddRange(new object[] { "بدهی", "بستانکاری" });
            cmbType.Location = new Point(140, 110);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(280, 34);
            cmbType.TabIndex = 5;
            // 
            // lblDesc
            // 
            lblDesc.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            lblDesc.Location = new Point(30, 151);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(100, 30);
            lblDesc.TabIndex = 6;
            lblDesc.Text = "توضیحات:";
            lblDesc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtDesc
            // 
            txtDesc.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            txtDesc.Location = new Point(140, 150);
            txtDesc.Name = "txtDesc";
            txtDesc.RightToLeft = RightToLeft.Yes;
            txtDesc.Size = new Size(280, 33);
            txtDesc.TabIndex = 7;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            lblDate.Location = new Point(30, 193);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(100, 30);
            lblDate.TabIndex = 8;
            lblDate.Text = "تاریخ:";
            lblDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            btnSave.Location = new Point(320, 240);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 35);
            btnSave.TabIndex = 10;
            btnSave.Text = "ذخیره";
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            btnCancel.Location = new Point(30, 240);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "لغو";
            btnCancel.Click += btnCancel_Click;
            // 
            // txtDay
            // 
            txtDay.Location = new Point(140, 195);
            txtDay.Name = "txtDay";
            txtDay.RightToLeft = RightToLeft.No;
            txtDay.Size = new Size(53, 29);
            txtDay.TabIndex = 12;
            txtDay.TextChanged += txtDay_TextChanged;
            txtDay.KeyPress += txtDay_KeyPress;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(309, 195);
            txtYear.Name = "txtYear";
            txtYear.RightToLeft = RightToLeft.No;
            txtYear.Size = new Size(111, 29);
            txtYear.TabIndex = 14;
            txtYear.KeyPress += txtYear_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(199, 198);
            label1.Name = "label1";
            label1.Size = new Size(14, 23);
            label1.TabIndex = 15;
            label1.Text = "/";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(284, 198);
            label2.Name = "label2";
            label2.Size = new Size(14, 23);
            label2.TabIndex = 16;
            label2.Text = "/";
            // 
            // txtMonth
            // 
            txtMonth.Location = new Point(225, 195);
            txtMonth.Name = "txtMonth";
            txtMonth.RightToLeft = RightToLeft.No;
            txtMonth.Size = new Size(53, 29);
            txtMonth.TabIndex = 13;
            txtMonth.KeyPress += txtMonth_KeyPress;
            // 
            // checkDone
            // 
            checkDone.AutoSize = true;
            checkDone.CheckAlign = ContentAlignment.MiddleRight;
            checkDone.Font = new Font("B Nazanin", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 178);
            checkDone.Location = new Point(183, 243);
            checkDone.Name = "checkDone";
            checkDone.Size = new Size(95, 32);
            checkDone.TabIndex = 17;
            checkDone.Text = "تسویه شده";
            checkDone.UseVisualStyleBackColor = true;
            // 
            // TransactionForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 284);
            Controls.Add(checkDone);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtYear);
            Controls.Add(txtMonth);
            Controls.Add(txtDay);
            Controls.Add(lblAmount);
            Controls.Add(txtAmount);
            Controls.Add(lblCurrency);
            Controls.Add(cmbCurrency);
            Controls.Add(lblType);
            Controls.Add(cmbType);
            Controls.Add(lblDesc);
            Controls.Add(txtDesc);
            Controls.Add(lblDate);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("B Nazanin", 10F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "TransactionForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ثبت تراکنش";
            Load += TransactionForm_Load;
            txtAmount.TabIndex = 0;
            cmbCurrency.TabIndex = 1;
            cmbType.TabIndex = 2;
            txtDesc.TabIndex = 3;
            txtDay.TabIndex = 4;
            txtMonth.TabIndex = 5;
            txtYear.TabIndex = 6;
            checkDone.TabIndex = 7;
            btnSave.TabIndex = 8;
            btnCancel.TabIndex = 9;

            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtDay;
        private TextBox txtYear;
        private Label label1;
        private Label label2;
        private TextBox txtMonth;
        private CheckBox checkDone;
    }
}
