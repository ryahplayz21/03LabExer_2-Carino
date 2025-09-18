namespace _03LabExer_2
{
    partial class frmAddProduct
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
            txtProduct = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtQty = new TextBox();
            label3 = new Label();
            txtSell = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cbCategory = new ComboBox();
            dtMfg = new DateTimePicker();
            dtExp = new DateTimePicker();
            RtDescription = new RichTextBox();
            label7 = new Label();
            btnAddProduct = new Button();
            gridViewProductList = new DataGridView();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)gridViewProductList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtProduct
            // 
            txtProduct.Location = new Point(134, 82);
            txtProduct.Name = "txtProduct";
            txtProduct.Size = new Size(246, 27);
            txtProduct.TabIndex = 0;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(23, 78);
            label1.Name = "label1";
            label1.Size = new Size(105, 37);
            label1.TabIndex = 1;
            label1.Text = "Product";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(23, 232);
            label2.Name = "label2";
            label2.Size = new Size(105, 37);
            label2.TabIndex = 3;
            label2.Text = "Qty.";
            // 
            // txtQty
            // 
            txtQty.Location = new Point(134, 236);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(246, 27);
            txtQty.TabIndex = 2;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(23, 279);
            label3.Name = "label3";
            label3.Size = new Size(105, 37);
            label3.TabIndex = 5;
            label3.Text = "Sell Price";
            // 
            // txtSell
            // 
            txtSell.Location = new Point(134, 279);
            txtSell.Name = "txtSell";
            txtSell.Size = new Size(246, 27);
            txtSell.TabIndex = 4;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(23, 117);
            label4.Name = "label4";
            label4.Size = new Size(105, 37);
            label4.TabIndex = 6;
            label4.Text = "Category";
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(23, 160);
            label5.Name = "label5";
            label5.Size = new Size(105, 37);
            label5.TabIndex = 7;
            label5.Text = "Mfg. Date";
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(23, 197);
            label6.Name = "label6";
            label6.Size = new Size(105, 37);
            label6.TabIndex = 8;
            label6.Text = "Exp. Date";
            // 
            // cbCategory
            // 
            cbCategory.FormattingEnabled = true;
            cbCategory.Location = new Point(134, 121);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(246, 28);
            cbCategory.TabIndex = 9;
            cbCategory.SelectedIndexChanged += cbCategory_SelectedIndexChanged;
            // 
            // dtMfg
            // 
            dtMfg.Location = new Point(134, 162);
            dtMfg.Name = "dtMfg";
            dtMfg.Size = new Size(246, 27);
            dtMfg.TabIndex = 10;
            // 
            // dtExp
            // 
            dtExp.Location = new Point(134, 195);
            dtExp.Name = "dtExp";
            dtExp.Size = new Size(246, 27);
            dtExp.TabIndex = 11;
            // 
            // RtDescription
            // 
            RtDescription.BackColor = Color.White;
            RtDescription.Location = new Point(538, 49);
            RtDescription.Name = "RtDescription";
            RtDescription.Size = new Size(402, 234);
            RtDescription.TabIndex = 12;
            RtDescription.Text = "";
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(538, 9);
            label7.Name = "label7";
            label7.Size = new Size(115, 37);
            label7.TabIndex = 13;
            label7.Text = "Description";
            // 
            // btnAddProduct
            // 
            btnAddProduct.ForeColor = Color.Black;
            btnAddProduct.Location = new Point(784, 297);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(156, 36);
            btnAddProduct.TabIndex = 14;
            btnAddProduct.Text = "ADD PRODUCT";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += button1_Click;
            // 
            // gridViewProductList
            // 
            gridViewProductList.BackgroundColor = SystemColors.ButtonFace;
            gridViewProductList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridViewProductList.Location = new Point(23, 339);
            gridViewProductList.Name = "gridViewProductList";
            gridViewProductList.RowHeadersWidth = 51;
            gridViewProductList.Size = new Size(917, 261);
            gridViewProductList.TabIndex = 15;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.images;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(12, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(98, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // frmAddProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Red;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(972, 612);
            Controls.Add(pictureBox1);
            Controls.Add(gridViewProductList);
            Controls.Add(btnAddProduct);
            Controls.Add(label7);
            Controls.Add(RtDescription);
            Controls.Add(dtExp);
            Controls.Add(dtMfg);
            Controls.Add(cbCategory);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtSell);
            Controls.Add(label2);
            Controls.Add(txtQty);
            Controls.Add(label1);
            Controls.Add(txtProduct);
            ForeColor = Color.Red;
            Name = "frmAddProduct";
            Text = "INVENTORY";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)gridViewProductList).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtProduct;
        private Label label1;
        private Label label2;
        private TextBox txtQty;
        private Label label3;
        private TextBox txtSell;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cbCategory;
        private DateTimePicker dtMfg;
        private DateTimePicker dtExp;
        private RichTextBox RtDescription;
        private Label label7;
        private Button btnAddProduct;
        private DataGridView gridViewProductList;
        private PictureBox pictureBox1;
    }
}
