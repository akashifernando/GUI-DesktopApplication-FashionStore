namespace FashionStore.UI
{
    partial class FormProductDetail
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
            groupBox1 = new GroupBox();
            idlabel1 = new Label();
            id = new Label();
            buttonUpdate = new Button();
            comboBox1 = new ComboBox();
            textBoxSlvl = new TextBox();
            textBoxPrice = new TextBox();
            textBoxPID = new TextBox();
            textBoxPName = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label4 = new Label();
            label2 = new Label();
            buttonDelete = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonDelete);
            groupBox1.Controls.Add(idlabel1);
            groupBox1.Controls.Add(id);
            groupBox1.Controls.Add(buttonUpdate);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(textBoxSlvl);
            groupBox1.Controls.Add(textBoxPrice);
            groupBox1.Controls.Add(textBoxPID);
            groupBox1.Controls.Add(textBoxPName);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.DarkBlue;
            groupBox1.Location = new Point(25, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(502, 573);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Product Detail";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // idlabel1
            // 
            idlabel1.AutoSize = true;
            idlabel1.Location = new Point(369, 28);
            idlabel1.Name = "idlabel1";
            idlabel1.Size = new Size(0, 38);
            idlabel1.TabIndex = 22;
            idlabel1.Visible = false;
            // 
            // id
            // 
            id.AutoSize = true;
            id.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            id.ForeColor = SystemColors.ActiveCaptionText;
            id.Location = new Point(465, 25);
            id.Name = "id";
            id.Size = new Size(0, 41);
            id.TabIndex = 21;
            // 
            // buttonUpdate
            // 
            buttonUpdate.BackColor = SystemColors.ActiveCaption;
            buttonUpdate.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonUpdate.ForeColor = SystemColors.ActiveCaptionText;
            buttonUpdate.Location = new Point(188, 511);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(128, 42);
            buttonUpdate.TabIndex = 20;
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = false;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Men", "Women", "Kids", "Accessories" });
            comboBox1.Location = new Point(253, 253);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(234, 39);
            comboBox1.TabIndex = 19;
            // 
            // textBoxSlvl
            // 
            textBoxSlvl.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxSlvl.Location = new Point(253, 421);
            textBoxSlvl.Name = "textBoxSlvl";
            textBoxSlvl.Size = new Size(234, 38);
            textBoxSlvl.TabIndex = 18;
            // 
            // textBoxPrice
            // 
            textBoxPrice.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPrice.Location = new Point(253, 340);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(234, 38);
            textBoxPrice.TabIndex = 17;
            // 
            // textBoxPID
            // 
            textBoxPID.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPID.Location = new Point(253, 78);
            textBoxPID.Name = "textBoxPID";
            textBoxPID.Size = new Size(234, 38);
            textBoxPID.TabIndex = 16;
            // 
            // textBoxPName
            // 
            textBoxPName.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPName.Location = new Point(253, 169);
            textBoxPName.Name = "textBoxPName";
            textBoxPName.Size = new Size(234, 38);
            textBoxPName.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(26, 416);
            label6.Name = "label6";
            label6.Size = new Size(165, 82);
            label6.TabIndex = 14;
            label6.Text = "Stock Level\r\n\r\n";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(26, 335);
            label5.Name = "label5";
            label5.Size = new Size(82, 41);
            label5.TabIndex = 13;
            label5.Text = "Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(26, 73);
            label3.Name = "label3";
            label3.Size = new Size(159, 41);
            label3.TabIndex = 10;
            label3.Text = "Product ID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(26, 248);
            label4.Name = "label4";
            label4.Size = new Size(139, 41);
            label4.TabIndex = 11;
            label4.Text = "Category\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(26, 164);
            label2.Name = "label2";
            label2.Size = new Size(209, 41);
            label2.TabIndex = 12;
            label2.Text = "Product Name";
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = SystemColors.ActiveCaption;
            buttonDelete.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonDelete.ForeColor = SystemColors.ActiveCaptionText;
            buttonDelete.Location = new Point(359, 511);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(128, 42);
            buttonDelete.TabIndex = 23;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // FormProductDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(539, 612);
            Controls.Add(groupBox1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormProductDetail";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormProductDetail";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button buttonUpdate;
        public ComboBox comboBox1;
        public TextBox textBoxSlvl;
        public TextBox textBoxPrice;
        public TextBox textBoxPID;
        public TextBox textBoxPName;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label label4;
        private Label label2;
        private Label id;
        private Label idlabel1;
        private Button buttonDelete;
    }
}