using BussinessLayer;
using LibraryApp.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LibraryApp.Items
{
    public partial class AddUpdateItemfrm : Form
    {
        //Prepare a delegate to send data back to the calling form
        public delegate void SendDataBack(int itemID);
        public event SendDataBack DataSent;
        Item item;
        enum EditMode { Add,
            Update
        }
        EditMode mode;
        string ImagePath;
        public AddUpdateItemfrm()
        {
            InitializeComponent();
            item = new Item();
            mode = EditMode.Add;
            _FillCategoriesComboBox();
            _resetFields();
        }
        public AddUpdateItemfrm(int itemID)
        {
            InitializeComponent();
            item = Item.FindItem(itemID);
            _FillCategoriesComboBox();
            if (item == null)
            {
                MessageBox.Show("Item not found.", "Error");
                this.Close();
            }
            else
            {
                mode = EditMode.Update;
                FillFormWithItemData();
            }
        }

        private void FillFormWithItemData()
        {
            tbItenName.Text = item.item_name;
            tbItemDescription.Text = item.item_description;
            nudCost.Value = item.item_cost;
            nudPrice.Value = item.item_price;
            if(!string.IsNullOrWhiteSpace(item.item_image))
            {
                if(File.Exists(item.item_image)){
                    pictureBox1.Image = Image.FromFile(item.item_image);
                    ImagePath = item.item_image;
                    lbRemovePicture.Visible = true;
                }
            }
            comboBox1.SelectedValue = item.category_id;
        }
        private void _resetFields()
        {
            //set every compenent to default value
            tbItenName.Text = "";
            tbItemDescription.Text = "";
            nudCost.Value = 0;
            nudPrice.Value = 0;
            comboBox1.SelectedIndex = -1;
            lbRemovePicture.Visible = false;
        }

        private void closebtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool HandleImage()
        {
            if(item.item_image != ImagePath)
            {
                if(!string.IsNullOrWhiteSpace(item.item_image))
                {
                    if(File.Exists(item.item_image))
                    {
                        try
                        {
                            File.Delete(item.item_image);
                        }catch(Exception ex)
                        {

                        }
                    }
                }
                if(ImagePath != null)
                {
                    string newImagePath = ImagePath;
                    if(clsUtil.HandleFileSaving(ref newImagePath))
                    {
                        item.item_image = newImagePath;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying The File");
                        return false;
                    }
                }
            }
            return true;
        }
        private List<KeyValuePair<string,int>> _FillTheList()
        {
            DataTable categoriesDT = Category.GetAllCategories();
            List<KeyValuePair<string, int>> categoriesList = new List<KeyValuePair<string, int>>();
            foreach (DataRow row in categoriesDT.Rows)
            {
                categoriesList.Add(new KeyValuePair<string, int>(
                    row["Name"].ToString(),
                    (int)row["Id"]
                ));
            }
            return categoriesList;
        }
        private void _FillCategoriesComboBox()
        {
            List<KeyValuePair<string, int>> categoriesList = _FillTheList();
            comboBox1.DataSource = categoriesList;
            comboBox1.DisplayMember = "Key";
            comboBox1.ValueMember = "Value";
        }
        private bool FillItemWithData()
        {
            item.item_name = tbItenName.Text;
            item.item_description = tbItemDescription.Text;
            item.item_cost = nudCost.Value;
            item.item_price = nudPrice.Value;
            item.category_id = (int)comboBox1.SelectedValue;
            if (!HandleImage())
                return false;
            return true;
        }
        private void savebtn_Click(object sender, EventArgs e)
        {
            if (!FillItemWithData())
            {
                return;
            }
            if(item.Save())
            {
                MessageBox.Show($"Item Saved Successfully With item ID {item.id}", "Success");
                //Send the item ID back to the calling form
                if(DataSent != null)
                    DataSent(item.id);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error Saving Item","Failure");
            }
        }

        private void lbAddPicture_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.InitialDirectory = "C:";
            openFileDialog1 .Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog1.Title = "Select an Image";
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ImagePath = openFileDialog1.FileName;
                pictureBox1.Image = Image.FromFile(ImagePath);
            }
            lbRemovePicture.Visible = true;
        }

        private void AddUpdateItemfrm_Load(object sender, EventArgs e)
        {
            _FillCategoriesComboBox();
        }
    }
}
