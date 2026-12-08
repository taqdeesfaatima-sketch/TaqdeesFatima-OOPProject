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
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
            btnViewProducts.Enabled = true;
            btnSearchProducts.Enabled = true;
            btnBuyProducts.Enabled = true;
            btnViewProducts.Click += btnViewProducts_Click;
            btnSearchProducts.Click += btnSearchProduct_Click;
            btnBuyProducts.Click += btnBuyProducts_Click;
            btnBack.Enabled = true;
            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;
        }
       

        private void btnViewProducts_Click(object sender, EventArgs e)
        {
            ViewAllProductsForm view = new ViewAllProductsForm();
            view.ShowDialog();
        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            SearchProductForm search = new SearchProductForm();
            search.ShowDialog();
        }

        private void btnBuyProducts_Click(object sender, EventArgs e)
        {
            BuyProductsForm buy = new BuyProductsForm();
            buy.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainDashboard dashboard = new MainDashboard();
            dashboard.Show();
            this.Close();
        }

       
    }
}
