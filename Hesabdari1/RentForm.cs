using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hesabdari1
{
    public partial class RentForm : Form
    {
        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string currentText = textBox.Text;
            int cursorPos = textBox.SelectionStart;
            bool hasDecimal = currentText.Contains('.');

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b' && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '.')
            {
                if (hasDecimal || cursorPos == 0 || string.IsNullOrEmpty(currentText))
                {
                    e.Handled = true;
                    return;
                }
            }

            if (char.IsDigit(e.KeyChar) && cursorPos == 0 && currentText.StartsWith("0") && !hasDecimal)
            {
                textBox.Text = e.KeyChar + currentText.Substring(1);
                textBox.SelectionStart = 1;
                e.Handled = true;
            }
        }
    }
}
