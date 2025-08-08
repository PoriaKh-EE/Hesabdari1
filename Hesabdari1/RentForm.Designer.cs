using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using Hesabdari1.Models;

namespace Hesabdari1
{
    partial class RentForm : Form
    {
        private List<RentTransaction> transactions = new List<RentTransaction>();
        private System.ComponentModel.IContainer components = null;
        private int PersonId;
        private AccountForm AF;

        public RentForm(int personId, AccountForm af)
        {
            InitializeComponent();
            PersonId = personId;
            AF = af;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblStartDate = new Label();
            txtYear = new TextBox();
            txtMonth = new TextBox();
            txtDay = new TextBox();
            lblSlash1 = new Label();
            lblSlash2 = new Label();
            lblMonths = new Label();
            nudMonths = new NumericUpDown();
            btnProcess = new Button();
            btnCancel = new Button();
            label1 = new Label();
            lblName = new Label();
            lblDesc = new Label();
            txtDesc = new TextBox();
            label2 = new Label();
            txtAmount = new TextBox();
            ((System.ComponentModel.ISupportInitialize)nudMonths).BeginInit();
            SuspendLayout();
            // 
            // lblStartDate
            // 
            lblStartDate.Font = new Font("B Nazanin", 18F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblStartDate.Location = new Point(-23, 82);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(133, 47);
            lblStartDate.TabIndex = 0;
            lblStartDate.Text = "تاریخ شروع:";
            lblStartDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(296, 91);
            txtYear.Name = "txtYear";
            txtYear.RightToLeft = RightToLeft.No;
            txtYear.Size = new Size(80, 33);
            txtYear.TabIndex = 1;
            txtYear.Text = "1404";
            txtYear.KeyPress += txtDate_KeyPress;
            // 
            // txtMonth
            // 
            txtMonth.Location = new Point(214, 91);
            txtMonth.Name = "txtMonth";
            txtMonth.RightToLeft = RightToLeft.No;
            txtMonth.Size = new Size(50, 33);
            txtMonth.TabIndex = 2;
            txtMonth.Text = "03";
            txtMonth.KeyPress += txtDate_KeyPress;
            // 
            // txtDay
            // 
            txtDay.Location = new Point(132, 91);
            txtDay.Name = "txtDay";
            txtDay.RightToLeft = RightToLeft.No;
            txtDay.Size = new Size(50, 33);
            txtDay.TabIndex = 3;
            txtDay.Text = "18";
            txtDay.KeyPress += txtDate_KeyPress;
            // 
            // lblSlash1
            // 
            lblSlash1.Location = new Point(270, 92);
            lblSlash1.Name = "lblSlash1";
            lblSlash1.Size = new Size(20, 30);
            lblSlash1.TabIndex = 4;
            lblSlash1.Text = "/";
            lblSlash1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSlash2
            // 
            lblSlash2.Location = new Point(188, 92);
            lblSlash2.Name = "lblSlash2";
            lblSlash2.Size = new Size(20, 30);
            lblSlash2.TabIndex = 5;
            lblSlash2.Text = "/";
            lblSlash2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMonths
            // 
            lblMonths.Font = new Font("B Nazanin", 18F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblMonths.Location = new Point(-12, 156);
            lblMonths.Name = "lblMonths";
            lblMonths.Size = new Size(122, 38);
            lblMonths.TabIndex = 6;
            lblMonths.Text = "تعداد ماه‌ها:";
            lblMonths.TextAlign = ContentAlignment.MiddleRight;
            // 
            // nudMonths
            // 
            nudMonths.Location = new Point(116, 156);
            nudMonths.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            nudMonths.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMonths.Name = "nudMonths";
            nudMonths.RightToLeft = RightToLeft.No;
            nudMonths.Size = new Size(100, 33);
            nudMonths.TabIndex = 7;
            nudMonths.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnProcess
            // 
            btnProcess.Location = new Point(226, 325);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(150, 35);
            btnProcess.TabIndex = 8;
            btnProcess.Text = "پردازش تراکنش‌ها";
            btnProcess.Click += btnProcess_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(5, 325);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 35);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "لغو";
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.Font = new Font("B Nazanin", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label1.Location = new Point(-23, 9);
            label1.Name = "label1";
            label1.Size = new Size(100, 56);
            label1.TabIndex = 10;
            label1.Text = "نام:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblName
            // 
            lblName.Font = new Font("B Nazanin", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblName.Location = new Point(116, 9);
            lblName.Name = "lblName";
            lblName.RightToLeft = RightToLeft.No;
            lblName.Size = new Size(260, 56);
            lblName.TabIndex = 11;
            lblName.Text = "-";
            lblName.TextAlign = ContentAlignment.MiddleRight;
            lblName.Click += label2_Click;
            // 
            // lblDesc
            // 
            lblDesc.Font = new Font("B Nazanin", 18F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblDesc.Location = new Point(5, 269);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(105, 46);
            lblDesc.TabIndex = 12;
            lblDesc.Text = "توضیحات:";
            lblDesc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtDesc
            // 
            txtDesc.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            txtDesc.Location = new Point(116, 278);
            txtDesc.Name = "txtDesc";
            txtDesc.RightToLeft = RightToLeft.Yes;
            txtDesc.Size = new Size(260, 33);
            txtDesc.TabIndex = 13;
            // 
            // label2
            // 
            label2.Font = new Font("B Nazanin", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label2.Location = new Point(5, 211);
            label2.Name = "label2";
            label2.Size = new Size(105, 46);
            label2.TabIndex = 14;
            label2.Text = "مبلغ اجاره:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            txtAmount.Location = new Point(116, 219);
            txtAmount.Name = "txtAmount";
            txtAmount.RightToLeft = RightToLeft.Yes;
            txtAmount.Size = new Size(260, 33);
            txtAmount.TabIndex = 15;
            txtAmount.KeyPress += txtAmount_KeyPress;
            // 
            // RentForm
            // 
            ClientSize = new Size(388, 368);
            Controls.Add(label2);
            Controls.Add(txtAmount);
            Controls.Add(lblDesc);
            Controls.Add(txtDesc);
            Controls.Add(lblName);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(lblStartDate);
            Controls.Add(txtYear);
            Controls.Add(txtMonth);
            Controls.Add(txtDay);
            Controls.Add(lblSlash1);
            Controls.Add(lblSlash2);
            Controls.Add(lblMonths);
            Controls.Add(nudMonths);
            Controls.Add(btnProcess);
            Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "RentForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "مدیریت تراکنش‌های اجاره";
            Load += RentForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudMonths).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void RentForm_Load(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفا یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            // Validate person belongs to current profile
            Models.Person person = Database.GetPersonById(PersonId);
            if (person == null || person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            lblName.Text = person.Name;
            txtDesc.Text = "اجاره";
        }

        private void txtDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits and backspace only
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفا یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate person belongs to current profile
            Models.Person person = Database.GetPersonById(PersonId);
            if (person == null || person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Persian date
            if (!int.TryParse(((TextBox)this.Controls["txtYear"]).Text, out int year) ||
                !int.TryParse(((TextBox)this.Controls["txtMonth"]).Text, out int month) ||
                !int.TryParse(((TextBox)this.Controls["txtDay"]).Text, out int day) ||
                !IsValidPersianDate(year, month, day))
            {
                MessageBox.Show("تاریخ نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int months = (int)((NumericUpDown)this.Controls["nudMonths"]).Value;
            PersianCalendar pc = new PersianCalendar();
            DateTime startDate;
            try
            {
                startDate = pc.ToDateTime(year, month, day, 0, 0, 0, 0);
            }
            catch
            {
                MessageBox.Show("تاریخ نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            transactions.Clear(); // Clear previous transactions
            int startDay = day; // Store the initial day to use for subsequent months
            string TextAmount = txtAmount.Text;

            for (int i = 0; i < months; i++)
            {
                // Calculate the target year and month
                int targetYear = year + ((month + i - 1) / 12);
                int targetMonth = (month + i - 1) % 12 + 1;

                // Determine the day: use startDay or the last day of the target month if startDay is too large
                int daysInMonth = pc.GetDaysInMonth(targetYear, targetMonth);
                int targetDay = Math.Min(startDay, daysInMonth);

                string persianDate = $"{targetYear}/{targetMonth:D2}/{targetDay:D2}";

                if (decimal.TryParse(TextAmount, out decimal amount) && amount > 0)
                {
                    transactions.Add(new RentTransaction
                    {
                        TransactionDate = persianDate,
                        Amount = amount
                    });
                }
                else
                {
                    MessageBox.Show("مبلغ نامعتبر است. تراکنش رد شد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                }
            }

            foreach (var tx in transactions)
            {
                MessageBox.Show($"{Database.AddTransaction(new Models.Transaction
                {
                    Amount = tx.Amount,
                    Date = tx.TransactionDate,
                    Type = "بستانکاری",
                    Currency = "ریال",
                    PersonId = PersonId,
                    Description = txtDesc.Text
                })}");
            }
            AF.reloadTransactions();
            Close();
        }

        private bool IsValidPersianDate(int year, int month, int day)
        {
            PersianCalendar pc = new PersianCalendar();
            if (month < 1 || month > 12 || year <= 0)
                return false;
            try
            {
                int daysInMonth = pc.GetDaysInMonth(year, month);
                return day >= 1 && day <= daysInMonth;
            }
            catch
            {
                return false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Empty event handler (can be removed if not needed)
        }

        private Label lblStartDate;
        private TextBox txtYear;
        private TextBox txtMonth;
        private TextBox txtDay;
        private Label lblSlash1;
        private Label lblSlash2;
        private Label lblMonths;
        private NumericUpDown nudMonths;
        private Button btnProcess;
        private Button btnCancel;
        private Label label1;
        private Label lblName;
        private Label lblDesc;
        private TextBox txtDesc;
        private Label label2;
        private TextBox txtAmount;
    }

    public class RentTransaction
    {
        public string TransactionDate { get; set; }
        public decimal Amount { get; set; }
    }
}