namespace Hesabdari1
{
    partial class BankTransactionForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtDay;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMonth;
        private System.Windows.Forms.Label lblBalanceBefore;
        private System.Windows.Forms.TextBox txtBalanceBefore;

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
            lblBalanceBefore = new Label();
            txtBalanceBefore = new TextBox();
            SuspendLayout();
            // 
            // lblAmount
            // 
            lblAmount.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            lblAmount.Location = new Point(12, 14);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(100, 30);
            lblAmount.TabIndex = 0;
            lblAmount.Text = "مبلغ:";
            lblAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            txtAmount.Location = new Point(122, 11);
            txtAmount.Name = "txtAmount";
            txtAmount.RightToLeft = RightToLeft.No;
            txtAmount.Size = new Size(280, 33);
            txtAmount.TabIndex = 0;
            txtAmount.KeyPress += txtAmount_KeyPress;
            txtAmount.Leave += txtAmount_Leave;
            // 
            // lblType
            // 
            lblType.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            lblType.Location = new Point(12, 53);
            lblType.Name = "lblType";
            lblType.Size = new Size(100, 30);
            lblType.TabIndex = 2;
            lblType.Text = "نوع تراکنش:";
            lblType.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            cmbType.Location = new Point(122, 52);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(280, 34);
            cmbType.TabIndex = 1;
            // 
            // lblDesc
            // 
            lblDesc.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            lblDesc.Location = new Point(12, 132);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(100, 30);
            lblDesc.TabIndex = 6;
            lblDesc.Text = "توضیحات:";
            lblDesc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtDesc
            // 
            txtDesc.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            txtDesc.Location = new Point(122, 131);
            txtDesc.Name = "txtDesc";
            txtDesc.RightToLeft = RightToLeft.Yes;
            txtDesc.Size = new Size(280, 33);
            txtDesc.TabIndex = 4;
            // 
            // lblDate
            // 
            lblDate.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            lblDate.Location = new Point(12, 171);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(100, 30);
            lblDate.TabIndex = 7;
            lblDate.Text = "تاریخ:";
            lblDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            btnSave.Location = new Point(302, 248);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 35);
            btnSave.TabIndex = 9;
            btnSave.Text = "ذخیره";
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            btnCancel.Location = new Point(17, 248);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "لغو";
            btnCancel.Click += btnCancel_Click;
            // 
            // txtDay
            // 
            txtDay.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            txtDay.Location = new Point(122, 170);
            txtDay.Name = "txtDay";
            txtDay.RightToLeft = RightToLeft.No;
            txtDay.Size = new Size(53, 33);
            txtDay.TabIndex = 5;
            txtDay.TextChanged += txtDay_TextChanged;
            txtDay.KeyPress += txtDay_KeyPress;
            // 
            // txtYear
            // 
            txtYear.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            txtYear.Location = new Point(291, 170);
            txtYear.Name = "txtYear";
            txtYear.RightToLeft = RightToLeft.No;
            txtYear.Size = new Size(111, 33);
            txtYear.TabIndex = 7;
            txtYear.KeyPress += txtYear_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            label1.Location = new Point(181, 173);
            label1.Name = "label1";
            label1.Size = new Size(17, 26);
            label1.TabIndex = 10;
            label1.Text = "/";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            label2.Location = new Point(266, 173);
            label2.Name = "label2";
            label2.Size = new Size(17, 26);
            label2.TabIndex = 11;
            label2.Text = "/";
            // 
            // txtMonth
            // 
            txtMonth.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            txtMonth.Location = new Point(207, 170);
            txtMonth.Name = "txtMonth";
            txtMonth.RightToLeft = RightToLeft.No;
            txtMonth.Size = new Size(53, 33);
            txtMonth.TabIndex = 6;
            txtMonth.KeyPress += txtMonth_KeyPress;
            // 
            // lblBalanceBefore
            // 
            lblBalanceBefore.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            lblBalanceBefore.Location = new Point(12, 92);
            lblBalanceBefore.Name = "lblBalanceBefore";
            lblBalanceBefore.Size = new Size(100, 30);
            lblBalanceBefore.TabIndex = 4;
            lblBalanceBefore.Text = "موجودی قبل:";
            lblBalanceBefore.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtBalanceBefore
            // 
            txtBalanceBefore.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            txtBalanceBefore.Location = new Point(122, 91);
            txtBalanceBefore.Name = "txtBalanceBefore";
            txtBalanceBefore.RightToLeft = RightToLeft.No;
            txtBalanceBefore.Size = new Size(280, 33);
            txtBalanceBefore.TabIndex = 2;
            txtBalanceBefore.KeyPress += txtAmount_KeyPress;
            txtBalanceBefore.Leave += txtBalanceBefore_Leave;
            // 
            // BankTransactionForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 295);
            Controls.Add(txtBalanceBefore);
            Controls.Add(lblBalanceBefore);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtYear);
            Controls.Add(txtMonth);
            Controls.Add(txtDay);
            Controls.Add(lblAmount);
            Controls.Add(txtAmount);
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
            Name = "BankTransactionForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ثبت تراکنش";
            Load += TransactionForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}