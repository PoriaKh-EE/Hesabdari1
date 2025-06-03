using System;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;

namespace Hesabdari1
{
    public partial class AccountForm : Form
    {
        public Models.Person Person { get; set; }
        public int PersonId { get; set; }

        public AccountForm(int personId)
        {
            InitializeComponent();
            PersonId = personId;
            Person = Database.GetPersonById(personId);
            lblName.Text = $"نام شخص: {Person.Name}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var transForm = new TransactionForm(PersonId);
            transForm.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listTransactions.SelectedItems.Count > 0)
            {
                Database.DeleteTransactionById((int)listTransactions.SelectedItems[0].Tag);
                listTransactions.Items.Remove(listTransactions.SelectedItems[0]);
            }
            else
                MessageBox.Show("لطفاً یک ردیف را برای حذف انتخاب کنید.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Placeholder for future save functionality
            Close();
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

        private void reloadTransactions()
        {
            // Clear existing items
            listTransactions.Items.Clear();

            Models.Transaction[] txs = Database.GetTransactionsByPersonId(PersonId);
            Models.Transaction[] sortedTxs = txs
            .OrderByDescending(t => t.Date)  // Sort as strings (descending)
            .ToArray();


            foreach (var tx in sortedTxs)
            {

                var item = new ListViewItem(tx.Date.ToString()); // First column
                item.SubItems.Add(tx.Type);                      // Second column
                item.SubItems.Add(tx.Amount.ToString("N0"));         // Third column
                item.SubItems.Add(tx.Currency);                  // Fourth column
                item.SubItems.Add(tx.Description);               // Fifth column
                item.Tag = tx.Id;

                listTransactions.Items.Add(item);
            }
        }


        private void AccountForm_Load(object sender, EventArgs e)
        {
            this.Text = $"{Person.Name}";
            ResizeColumns();
            Resize += (s, e) => ResizeColumns();
            // listTransactions.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            reloadTransactions();

        }

        private void listTransactions_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ListTransactions_DoubleClick(object sender, EventArgs e)
        {
            if (listTransactions.SelectedItems.Count > 0)
            {
                var item = listTransactions.SelectedItems[0];
                var txId = item.Tag?.ToString() ?? "Null";

                // Retrieve details from subitems
                string date = item.SubItems[0].Text;
                string type = item.SubItems[1].Text;
                string amount = item.SubItems[2].Text;
                string currency = item.SubItems[3].Text;
                string description = item.SubItems[4].Text;

                string message = $"🧾 Transaction ID: {txId}\n📅 Date: {date}\n📄 Type: {type}\n💰 Amount: {amount} {currency}\n📝 Description: {description}";

                MessageBox.Show(message, "Transaction Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listTransactions.SelectedItems.Count > 0)
            {
                int txid = Int32.Parse(listTransactions.SelectedItems[0].Tag?.ToString() ?? "-1");
                var transForm = new TransactionForm(PersonId, txid);
                transForm.ShowDialog();
            }
            else
                MessageBox.Show("لطفاً یک ردیف را برای حذف انتخاب کنید.");
            
        }
    }
}
