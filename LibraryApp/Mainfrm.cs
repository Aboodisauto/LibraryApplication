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
using LibraryApp.Inventory;
using LibraryApp.Items;

namespace LibraryApp
{
    public partial class Mainfrm : Form
    {
        private User _loggedUser;
        public Mainfrm(User LoggedUser)
        {
            InitializeComponent();
            _loggedUser = LoggedUser;
            _FillStatusBar();
        }
        private void _FillStatusBar()
        {
            string LoggedUsertext = "Current User: " + _loggedUser.UserName; 
            string DateTimeText = "| Date and Time: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            LoggedUserSL.Text = LoggedUsertext;
            DateTimeSL.Text = DateTimeText;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _FillStatusBar();
        }

        private void inventoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Inventoryfrm inventoryfrm = new Inventoryfrm();
            inventoryfrm.ShowDialog();
        }

        private void addItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddUpdateItemfrm addUpdateItemfrm = new AddUpdateItemfrm();
            addUpdateItemfrm.ShowDialog();
        }

        private void browseItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BrowseItemsfrm frm = new BrowseItemsfrm();
            frm.ShowDialog();
        }

        private void findItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FindItemfrm frm = new FindItemfrm();
            frm.ShowDialog();
        }
    }
}
