using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desktop_App
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            AddProductForm add = new AddProductForm();
            add.ShowDialog();
        }

        private void btnViewAllProducts_Click(object sender, EventArgs e)
        {
            ViewAllProductsForm view = new ViewAllProductsForm();
            view.Show();
        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            SearchProductForm search = new SearchProductForm();
            search.Show();
        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            UpdateProductForm update = new UpdateProductForm();
            update.ShowDialog();
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        { DeleteProductForm deleteForm= new DeleteProductForm();
            deleteForm.Show();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainDashboard dashboard = new MainDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateProductForm f = new UpdateProductForm();
            f.Show();
        }
    }
}

