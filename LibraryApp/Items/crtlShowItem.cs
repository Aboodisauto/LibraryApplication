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
    public partial class crtlShowItem : UserControl
    {
        Item item;
        public crtlShowItem()
        {
            InitializeComponent();
        }
        public void FillItemData(int ItemID)
        {
            item = Item.FindItem(ItemID);
            if (item == null)
            {
                MessageBox.Show("Couldn't Fetch The Item Data !" , "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Category category = Category.FindCategory(item.category_id);
            lbCategory.Text = category.Name;
            lbItemName.Text = item.item_name;
            lbPrice.Text = item.item_price.ToString();
            lbCost.Text = item.item_cost.ToString();
            if(string.IsNullOrEmpty(item.item_image))
            {
                pbItemPicture.Image = Properties.Resources.itemPlaceHolder;
            }
            else
            {
                pbItemPicture.Image = Image.FromFile(item.item_image);
            }
            tbItemDescription.Text = item.item_description;
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        public void _Clear()
        {
            lbCategory.Text = "";
            lbItemName.Text = "";
            lbPrice.Text = "";
            lbCost.Text = "";
            pbItemPicture.Image = Properties.Resources.itemPlaceHolder;
            tbItemDescription.Text = "";
        }
        private void llbEditItem_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AddUpdateItemfrm addUpdateItemfrm = new AddUpdateItemfrm(item.id);
            addUpdateItemfrm.ShowDialog();
            FillItemData(item.id);
        }
    }
}
