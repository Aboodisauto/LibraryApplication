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

namespace LibraryApp.Inventory
{
    public partial class Inventoryfrm : Form
    {
        private List<KeyValuePair<string, int>> _branchNames;

        public Inventoryfrm()
        {
            InitializeComponent();
            InitializeInventory();
        }

        private void InitializeInventory()
        {
            try
            {
                LoadBranches();
                if (_branchNames.Count > 0)
                {
                    SetComboBoxData();
                    SelectDefaultBranch();
                }
                else
                {
                    MessageBox.Show("No branches available.", "Warning");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Initialization failed: {ex.Message}", "Error");
                this.Close();
            }
        }

        private void LoadBranches()
        {
            _branchNames = new List<KeyValuePair<string, int>>();
            DataTable branches = Branch.GetAllBranches();

            if (branches == null || branches.Rows.Count == 0)
                return;

            foreach (DataRow row in branches.Rows)
            {
                _branchNames.Add(new KeyValuePair<string, int>(
                    row["BranchName"].ToString(),
                    Convert.ToInt32(row["id"])));
            }
        }

        private void SetComboBoxData()
        {
            cbBranches.DataSource = new BindingSource(_branchNames, null);
            cbBranches.DisplayMember = "Key";
            cbBranches.ValueMember = "Value";
        }

        private void SelectDefaultBranch()
        {
            if (cbBranches.Items.Count > 0)
            {
                cbBranches.SelectedIndex = 0;
            }
        }

        private void LoadInventory(int branchId)
        {
            try
            {
                DataTable inventory = BranchInventory.FetchBranchInventory(branchId);
                dgvInventory.DataSource = inventory;

                if (inventory == null || inventory.Rows.Count == 0)
                {
                    MessageBox.Show("No inventory found for this branch.", "Info");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inventory: {ex.Message}", "Error");
            }
        }

        private void cbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbBranches.SelectedValue is int branchId)
            {
                LoadInventory(branchId);
            }
        }
    }
}
