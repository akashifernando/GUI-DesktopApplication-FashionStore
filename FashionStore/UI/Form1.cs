using FashionStore.Manager;
using FashionStore.Models;
using FashionStore.UI;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace FashionStore
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            try
            {
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void LoadData()
        {
            ProductManager productManager = new ProductManager();
            var products = productManager.GetAll();
            dataGridView1.Rows.Clear();

            foreach (var product in products)
            {
                dataGridView1.Rows.Add(
                    product.ProductID,
                    product.ProductName,
                    product.Category,
                    product.Price,
                    product.StockLevel
                );
            }
        }
        ProductManager _productManager = new ProductManager();

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxPID.Text))
            {
                MessageBox.Show("Please enter ProductID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPID.Focus();
                return;
            }

            if (string.IsNullOrEmpty(textBoxPName.Text))
            {
                MessageBox.Show("Please enter Product ame.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPName.Focus();
                return;
            }


            //if (comboBoxCate.SelectedValue == null)
            //{
            //    MessageBox.Show("Please select a category.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    comboBoxCate.Focus();
            //    return;
            //}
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
            try
            {

                Product product = new Product();
                product.ProductID = int.Parse(textBoxPID.Text);
                product.ProductName = textBoxPName.Text;
                product.Category = comboBox1.Text;
                product.Price = int.Parse(textBoxPrice.Text);
                product.StockLevel = int.Parse(textBoxSlvl.Text);

                if (_productManager.Add(product))
                {
                    MessageBox.Show("Product has been saved.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reset();

                }
                else
                {
                    MessageBox.Show("Product saved failed.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Reset()
        {
            textBoxPID.Text = String.Empty;
            textBoxPName.Clear();
            textBoxPrice.Clear();
            textBoxSlvl.Clear();
            LoadData();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxPID_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                DataGridViewRow dr = dataGridView1.SelectedRows[0];
                FormProductDetail form = new FormProductDetail(this);
                form.textBoxPID.Text = dr.Cells[0].Value.ToString();
                form.textBoxPName.Text = dr.Cells[1].Value.ToString();
                form.comboBox1.Text = dr.Cells[2].Value.ToString();
                form.textBoxPrice.Text = dr.Cells[3].Value.ToString();
                form.textBoxSlvl.Text = dr.Cells[4].Value.ToString();
                form.ShowDialog();
                //DataGridViewRow dr = dataGridView1.SelectedRows[0];
                //FormProductDetail form = new FormProductDetail();
                
                //form.idla
                ////form.textBoxPID.Text= dr.Cells[0].Value.ToString();
                //form.ShowDialog();
          

                ////     frm.textPID.Text = dr.Cells[0].Value.ToString();
                ////frm.textBoxPName.Text = dr.Cells[1].Value.ToString();
                ////frm.comboBoxCate.Text = dr.Cells[2].Value.ToString();
                ////frm.textBoxPrice.Text = dr.Cells[3].Value.ToString();
                ////frm.textBoxSLvl.Text = dr.Cells[4].Value.ToString();
                ////frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
