using FashionStore.Manager;
using FashionStore.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace FashionStore.UI
{
    public partial class FormProductDetail : Form
    {
        //public FormProductDetail()
        //{
        //    InitializeComponent();
        //}
        Form1 form;
        public FormProductDetail(Form1 form)
        {
            InitializeComponent();
            this.form = form;
        }
        ProductManager _productManager = new ProductManager();
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxPID.Text))
                {
                    MessageBox.Show("Please enter ProductID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxPID.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(textBoxPName.Text))
                {
                    MessageBox.Show("Please enter Product Name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxPName.Focus();
                    return;
                }



                if (string.IsNullOrWhiteSpace(textBoxPrice.Text))
                {
                    MessageBox.Show("Please enter Price.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxPrice.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(textBoxSlvl.Text))
                {
                    MessageBox.Show("Please enter Stock Level.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxSlvl.Focus();
                    return;
                }
                Product product = new Product();
                product.ProductID = int.Parse(textBoxPID.Text);
                product.ProductName = textBoxPName.Text;
                product.Category = comboBox1.Text;
                product.Price = int.Parse(textBoxPrice.Text);
                product.StockLevel = int.Parse(textBoxSlvl.Text);

                if (_productManager.Update(product))
                {
                    MessageBox.Show("Product has been updated.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    form.LoadData();

                }
                else
                {
                    MessageBox.Show("Product updated failed.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Do you want to delete this product?", "Question",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Get ProductID from the textbox
                    int productID = int.Parse(textBoxPID.Text);

                    bool isDelete = _productManager.Delete(productID);

                    if (isDelete)
                    {
                        MessageBox.Show("Product has been removed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh data in Form1
                        form.LoadData();

                        // Close detail form
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Product removal failed.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
