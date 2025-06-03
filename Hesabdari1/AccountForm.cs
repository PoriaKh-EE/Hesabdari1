using System;
using System.Windows.Forms;

namespace Hesabdari1
{
    public partial class AccountForm : Form
    {
        public string PersonName { get; set; }

        public AccountForm(string personName)
        {
            InitializeComponent();
            PersonName = personName;
            lblName.Text = $"نام شخص: {PersonName}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var transForm = new TransactionForm();
            transForm.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listTransactions.SelectedItems.Count > 0)
                listTransactions.Items.Remove(listTransactions.SelectedItems[0]);
            else
                MessageBox.Show("لطفاً یک ردیف را برای حذف انتخاب کنید.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Placeholder for future save functionality
            MessageBox.Show("ذخیره‌سازی در آینده پیاده‌سازی خواهد شد.");
        }

        private string PromptInput(string message)
        {
            // Simple way to get input from user
            return Microsoft.VisualBasic.Interaction.InputBox(message, "ورود اطلاعات", "");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void ResizeColumns()
        {
            int totalWidth = listTransactions.ClientSize.Width;

            // عرض ثابت برای بقیه ستون‌ها
            colDate.Width = colDate.Width;
            colType.Width = colType.Width;
            colAmount.Width = colAmount.Width;
            colCur.Width = colCur.Width;

            // محاسبه‌ی باقی‌مانده برای توضیحات
            int usedWidth = colDate.Width + colType.Width + colAmount.Width + colCur.Width;
            colDesc.Width = totalWidth - usedWidth - 2; // -2 برای اطمینان از عدم نمایش اسکرول افقی
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            this.Text = $"{PersonName}";
            ResizeColumns();
            Resize += (s, e) => ResizeColumns();
            // listTransactions.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
        }
    }
}
