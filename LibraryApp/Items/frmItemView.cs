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
    public partial class frmItemView : Form
    {
        int _ItemID;
        public frmItemView(int ItemID)
        {
            InitializeComponent();
            _ItemID = ItemID;
            crtlShowItem1.FillItemData(_ItemID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
