namespace FashionStore
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBoxPName = new TextBox();
            textBoxPID = new TextBox();
            textBoxPrice = new TextBox();
            textBoxSlvl = new TextBox();
            comboBox1 = new ComboBox();
            buttonSave = new Button();
            dataGridView1 = new DataGridView();
            ProductID = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            Category = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            StockLevel = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(7, 14);
            label1.Name = "label1";
            label1.Size = new Size(1240, 69);
            label1.TabIndex = 0;
            label1.Text = "ASHI FASHION STORE";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(28, 228);
            label2.Name = "label2";
            label2.Size = new Size(209, 41);
            label2.TabIndex = 1;
            label2.Text = "Product Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(28, 137);
            label3.Name = "label3";
            label3.Size = new Size(159, 41);
            label3.TabIndex = 1;
            label3.Text = "Product ID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(28, 312);
            label4.Name = "label4";
            label4.Size = new Size(139, 41);
            label4.TabIndex = 1;
            label4.Text = "Category\r\n";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(28, 399);
            label5.Name = "label5";
            label5.Size = new Size(82, 41);
            label5.TabIndex = 2;
            label5.Text = "Price";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(28, 480);
            label6.Name = "label6";
            label6.Size = new Size(165, 82);
            label6.TabIndex = 3;
            label6.Text = "Stock Level\r\n\r\n";
            // 
            // textBoxPName
            // 
            textBoxPName.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPName.Location = new Point(255, 233);
            textBoxPName.Name = "textBoxPName";
            textBoxPName.Size = new Size(234, 38);
            textBoxPName.TabIndex = 4;
            // 
            // textBoxPID
            // 
            textBoxPID.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPID.Location = new Point(255, 142);
            textBoxPID.Name = "textBoxPID";
            textBoxPID.Size = new Size(234, 38);
            textBoxPID.TabIndex = 5;
            textBoxPID.TextChanged += textBoxPID_TextChanged;
            // 
            // textBoxPrice
            // 
            textBoxPrice.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPrice.Location = new Point(255, 404);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(234, 38);
            textBoxPrice.TabIndex = 6;
            // 
            // textBoxSlvl
            // 
            textBoxSlvl.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxSlvl.Location = new Point(255, 485);
            textBoxSlvl.Name = "textBoxSlvl";
            textBoxSlvl.Size = new Size(234, 38);
            textBoxSlvl.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Men", "Women", "Kids", "Accessories" });
            comboBox1.Location = new Point(255, 317);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(234, 39);
            comboBox1.TabIndex = 8;
            // 
            // buttonSave
            // 
            buttonSave.BackColor = SystemColors.ActiveCaption;
            buttonSave.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSave.ForeColor = SystemColors.ActiveCaptionText;
            buttonSave.Location = new Point(361, 579);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(128, 42);
            buttonSave.TabIndex = 9;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = false;
            buttonSave.Click += buttonSave_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ProductID, ProductName, Category, Price, StockLevel });
            dataGridView1.Location = new Point(533, 142);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(683, 582);
            dataGridView1.TabIndex = 10;
            dataGridView1.RowHeaderMouseDoubleClick += dataGridView1_RowHeaderMouseDoubleClick;
            // 
            // ProductID
            // 
            ProductID.HeaderText = "ProductID";
            ProductID.MinimumWidth = 6;
            ProductID.Name = "ProductID";
            // 
            // ProductName
            // 
            ProductName.HeaderText = "ProductName";
            ProductName.MinimumWidth = 6;
            ProductName.Name = "ProductName";
            // 
            // Category
            // 
            Category.HeaderText = "Category";
            Category.MinimumWidth = 6;
            Category.Name = "Category";
            // 
            // Price
            // 
            Price.HeaderText = "Price";
            Price.MinimumWidth = 6;
            Price.Name = "Price";
            // 
            // StockLevel
            // 
            StockLevel.HeaderText = "StockLevel";
            StockLevel.MinimumWidth = 6;
            StockLevel.Name = "StockLevel";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1253, 760);
            Controls.Add(dataGridView1);
            Controls.Add(buttonSave);
            Controls.Add(comboBox1);
            Controls.Add(textBoxSlvl);
            Controls.Add(textBoxPrice);
            Controls.Add(textBoxPID);
            Controls.Add(textBoxPName);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBoxPName;
        private TextBox textBoxPID;
        private TextBox textBoxPrice;
        private TextBox textBoxSlvl;
        private ComboBox comboBox1;
        private Button buttonSave;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn Category;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn StockLevel;
    }
}
