using BussinessLayer;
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
    public partial class BrowseItemsfrm : Form
    {
        private BindingSource bs = new BindingSource();
        DataTable dt;
        public BrowseItemsfrm()
        {
            InitializeComponent();
            cbSearchBy.Items.Add(Text = "None");
            _refreshDataGridView();
            _fillTheComboBoxWithColumnsNames();
            cbSearchBy.SelectedIndex = 0;
        }
        public void _refreshDataGridView()
        {
            dt = Item.GetAllItems();
            bs.DataSource = dt;
            dgvItems.DataSource = bs;
        }
        private string[] _getColumnsNames() 
        {
            // get the column names by filling the table with the data from the database and then getting the column names from the table
            
            string[] columns = new string[dt.Columns.Count];
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                columns[i] = dt.Columns[i].ColumnName;
            }
            return columns;
        }
        private void _fillTheComboBoxWithColumnsNames()
        {
            string[] columns = _getColumnsNames();
            foreach (string column in columns)
            {
                cbSearchBy.Items.Add(column);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (cbSearchBy.SelectedIndex == -1)
                return;

            string column = cbSearchBy.Text;
            string value = tbSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                bs.RemoveFilter();
                return;
            }

            switch (column)
            {
                case "Price":
                case "Cost":
                case "Item ID":

                    if (decimal.TryParse(value, out decimal number))
                        bs.Filter = $"[{column}] = {number}";
                    else
                        bs.RemoveFilter();

                    break;

                default:

                    value = value.Replace("'", "''"); // Prevent filter errors
                    bs.Filter = $"Convert([{column}], 'System.String') LIKE '%{value}%'";
                    break;
            }
        }

        private void cbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbSearch.Clear();
            if (cbSearchBy.Text == "None")
            {
                tbSearch.Enabled = false;
            }
            else
            {
                tbSearch.Enabled = true;
                if (cbSearchBy.Text == "Price" ||
                    cbSearchBy.Text == "Cost" ||
                    cbSearchBy.Text == "Item ID")
                {
                    tbSearch.KeyPress -= tbSearch_KeyPress_All;
                    tbSearch.KeyPress += tbSearch_KeyPress_Number;
                }
                else
                {
                    tbSearch.KeyPress -= tbSearch_KeyPress_Number;
                    tbSearch.KeyPress += tbSearch_KeyPress_All;
                }
            }
        }
        private void tbSearch_KeyPress_Number(object sender, KeyPressEventArgs e)
        {
            // Allow digits, backspace, and decimal point
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Allow only one decimal point
            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
            {
                e.Handled = true;
            }
        }
        private void tbSearch_KeyPress_All(object sender, KeyPressEventArgs e)
        {
            // No restrictions
        }

        private void cmsItems_Opening(object sender, CancelEventArgs e)
        {

        }

        private void editItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int itemId = Convert.ToInt32(dgvItems.CurrentRow.Cells["Item ID"].Value);
            AddUpdateItemfrm addUpdateItemfrm = new AddUpdateItemfrm(itemId);
            addUpdateItemfrm.ShowDialog();
            _refreshDataGridView();
        }

        private void deleteItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int itemId = Convert.ToInt32(dgvItems.CurrentRow.Cells["Item ID"].Value);
            if(MessageBox.Show("Are you sure you want to delete this item?", "Delete Item", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (Item.DeleteItem(itemId))
                {
                    MessageBox.Show("Item deleted successfully.", "Delete Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to delete item.", "Delete Item", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                    _refreshDataGridView();
            }
        }

        private void addItembtn_Click(object sender, EventArgs e)
        {
            AddUpdateItemfrm frm = new AddUpdateItemfrm();
            frm.ShowDialog();
            _refreshDataGridView();
        }

        private void showItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int itemID = Convert.ToInt32(dgvItems.CurrentRow.Cells["Item ID"].Value);
            frmItemView frm = new frmItemView(itemID);
            frm.ShowDialog();
            _refreshDataGridView();
        }
    }
}
