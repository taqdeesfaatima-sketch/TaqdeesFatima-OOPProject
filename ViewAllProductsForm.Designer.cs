namespace Desktop_App
{
    partial class ViewAllProductsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblTotalProducts = new System.Windows.Forms.Label();
            this.lblAvailableProducts = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.dgvProducts.Name = "dgvProducts";
            
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblHeading.Location = new System.Drawing.Point(176, 26);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(316, 48);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "View All Products";
            // 
            // lblTotalProducts
            // 
            this.lblTotalProducts.AutoSize = true;
            this.lblTotalProducts.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalProducts.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTotalProducts.Location = new System.Drawing.Point(227, 140);
            this.lblTotalProducts.Name = "lblTotalProducts";
            this.lblTotalProducts.Size = new System.Drawing.Size(163, 30);
            this.lblTotalProducts.TabIndex = 1;
            this.lblTotalProducts.Text = "Total Products";
            // 
            // lblAvailableProducts
            // 
            this.lblAvailableProducts.AutoSize = true;
            this.lblAvailableProducts.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableProducts.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblAvailableProducts.Location = new System.Drawing.Point(199, 205);
            this.lblAvailableProducts.Name = "lblAvailableProducts";
            this.lblAvailableProducts.Size = new System.Drawing.Size(207, 30);
            this.lblAvailableProducts.TabIndex = 2;
            this.lblAvailableProducts.Text = "Available Products";
            // 
            // dgcProducts
            // 
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(77, 262);
            this.dgvProducts.Name = "dgcProducts";
            this.dgvProducts.RowHeadersWidth = 62;
            this.dgvProducts.RowTemplate.Height = 28;
            this.dgvProducts.Size = new System.Drawing.Size(550, 176);
            this.dgvProducts.TabIndex = 3;
            // 
            // ViewAllProductsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.lblAvailableProducts);
            this.Controls.Add(this.lblTotalProducts);
            this.Controls.Add(this.lblHeading);
            this.Name = "ViewAllProductsForm";
            this.Text = "ViewProductForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblTotalProducts;
        private System.Windows.Forms.Label lblAvailableProducts;
        private System.Windows.Forms.DataGridView dgvProducts;
    }
}