using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;

namespace Hesabdari1
{
    partial class RentForm : Form
    {
        private List<RentTransaction> transactions = new List<RentTransaction>();
        private System.ComponentModel.IContainer components = null;

        public RentForm()
        {
            InitializeComponent();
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
            dgvTransactions = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudMonths).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
            SuspendLayout();
            // 
            // lblStartDate
            // 
            lblStartDate.Location = new Point(-6, 21);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(100, 30);
            lblStartDate.TabIndex = 0;
            lblStartDate.Text = "تاریخ شروع:";
            lblStartDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(280, 20);
            txtYear.Name = "txtYear";
            txtYear.RightToLeft = RightToLeft.No;
            txtYear.Size = new Size(80, 33);
            txtYear.TabIndex = 1;
            txtYear.Text = "1404";
            txtYear.KeyPress += txtDate_KeyPress;
            // 
            // txtMonth
            // 
            txtMonth.Location = new Point(190, 20);
            txtMonth.Name = "txtMonth";
            txtMonth.RightToLeft = RightToLeft.No;
            txtMonth.Size = new Size(50, 33);
            txtMonth.TabIndex = 2;
            txtMonth.Text = "03";
            txtMonth.KeyPress += txtDate_KeyPress;
            // 
            // txtDay
            // 
            txtDay.Location = new Point(100, 20);
            txtDay.Name = "txtDay";
            txtDay.RightToLeft = RightToLeft.No;
            txtDay.Size = new Size(50, 33);
            txtDay.TabIndex = 3;
            txtDay.Text = "18";
            txtDay.KeyPress += txtDate_KeyPress;
            // 
            // lblSlash1
            // 
            lblSlash1.Location = new Point(260, 20);
            lblSlash1.Name = "lblSlash1";
            lblSlash1.Size = new Size(20, 30);
            lblSlash1.TabIndex = 4;
            lblSlash1.Text = "/";
            lblSlash1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSlash2
            // 
            lblSlash2.Location = new Point(170, 20);
            lblSlash2.Name = "lblSlash2";
            lblSlash2.Size = new Size(20, 30);
            lblSlash2.TabIndex = 5;
            lblSlash2.Text = "/";
            lblSlash2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMonths
            // 
            lblMonths.Location = new Point(-6, 63);
            lblMonths.Name = "lblMonths";
            lblMonths.Size = new Size(100, 30);
            lblMonths.TabIndex = 6;
            lblMonths.Text = "تعداد ماه‌ها:";
            lblMonths.TextAlign = ContentAlignment.MiddleRight;
            // 
            // nudMonths
            // 
            nudMonths.Location = new Point(100, 63);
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
            btnProcess.Location = new Point(210, 61);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(150, 35);
            btnProcess.TabIndex = 8;
            btnProcess.Text = "پردازش تراکنش‌ها";
            btnProcess.Click += btnProcess_Click;
            // 
            // dgvTransactions
            // 
            dgvTransactions.Location = new Point(20, 140);
            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.RightToLeft = RightToLeft.Yes;
            dgvTransactions.Size = new Size(540, 200);
            dgvTransactions.TabIndex = 9;
            // 
            // RentForm
            // 
            ClientSize = new Size(584, 361);
            Controls.Add(lblStartDate);
            Controls.Add(txtYear);
            Controls.Add(txtMonth);
            Controls.Add(txtDay);
            Controls.Add(lblSlash1);
            Controls.Add(lblSlash2);
            Controls.Add(lblMonths);
            Controls.Add(nudMonths);
            Controls.Add(btnProcess);
            Controls.Add(dgvTransactions);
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
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void RentForm_Load(object sender, EventArgs e)
        {
            // Ensure Persian font is applied
            foreach (Control c in this.Controls)
            {
                c.Font = new Font("B Nazanin", 12F, FontStyle.Bold);
            }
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

            for (int i = 0; i < months; i++)
            {
                DateTime transactionDate = startDate.AddMonths(i);
                PersianCalendar pcDisplay = new PersianCalendar();
                string persianDate = $"{pcDisplay.GetYear(transactionDate)}/{pcDisplay.GetMonth(transactionDate):D2}/{pcDisplay.GetDayOfMonth(transactionDate):D2}";

                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    $"مبلغ اجاره برای {persianDate} وارد کنید:",
                    "مبلغ اجاره",
                    "0.00");

                if (decimal.TryParse(input, out decimal amount) && amount >= 0)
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
                }
            }

            // Refresh DataGridView
            ((DataGridView)this.Controls["dgvTransactions"]).DataSource = null;
            ((DataGridView)this.Controls["dgvTransactions"]).DataSource = transactions;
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

        private Label lblStartDate;
        private TextBox txtYear;
        private TextBox txtMonth;
        private TextBox txtDay;
        private Label lblSlash1;
        private Label lblSlash2;
        private Label lblMonths;
        private NumericUpDown nudMonths;
        private Button btnProcess;
        private DataGridView dgvTransactions;
    }

    public class RentTransaction
    {
        public string TransactionDate { get; set; }
        public decimal Amount { get; set; }
    }
}