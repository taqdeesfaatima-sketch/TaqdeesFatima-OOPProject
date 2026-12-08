using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataBase_Project.Admin;

namespace Desktop_App
{
    public partial class AddProductForm : Form
    {
        public AddProductForm()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtProductID.Clear();
            txtProductName.Clear();
            txtProductName1.Clear();
            txtCategory.Clear();
            txtQuantity.Clear();
            txtBuyPrice.Clear();
            txtSellPrice.Clear();
            txtSupplierName.Clear();
            txtStatus.Clear();

            dtpExpiryDate.Value = DateTime.Today;
        }

        private void btnBack_Click(object sender, EventArgs e) { 
        
            this.Close();
        }
        

        private void txtProductName1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtProductID_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtProductID.Text) ||
                    string.IsNullOrWhiteSpace(txtProductName.Text))
                {
                    MessageBox.Show("Product ID aur Name zaroori hain.");
                    return;
                }

                Product p = new Product();
                p.Id = int.Parse(txtProductID.Text);
                p.productName = txtProductName.Text;
                p.category = txtCategory.Text;
                p.supplierName = txtSupplierName.Text;
                p.expiryDate = dtpExpiryDate.Value.ToString("yyyy-MM-dd");
                p.status = txtStatus.Text;
                p.quantity = int.Parse(txtQuantity.Text);
                p.buyPrice = float.Parse(txtBuyPrice.Text);
                p.sellPrice = float.Parse(txtSellPrice.Text);
                p.soldQty = 0;
                p.totalSale = 0;

                AdminService service = new AdminService();
                service.addproduct(p);

                MessageBox.Show("Product saved successfully!");
                btnClear_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}

