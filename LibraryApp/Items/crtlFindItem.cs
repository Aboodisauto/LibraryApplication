using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryApp.Items
{
    public partial class crtlFindItem : UserControl
    {
        public crtlFindItem()
        {
            InitializeComponent();
            crtlShowItem1.llbEditItem.Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text.Trim()))
            {
                MessageBox.Show("Please enter an item name to search.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            crtlShowItem1.llbEditItem.Visible = true;
            crtlShowItem1.FillItemData(Convert.ToInt32(textBox1.Text));
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back)
            {
                // Allow digits and backspace
                e.Handled = false;
            }
            else
            {
                // Disallow other characters
                e.Handled = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            crtlShowItem1._Clear();
            crtlShowItem1.llbEditItem.Visible = false;
        }
    }
}
