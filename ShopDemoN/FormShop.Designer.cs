namespace ShopDemoN
{
    partial class FormShop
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
            components = new System.ComponentModel.Container();
            LabelFilter = new Label();
            labelSort = new Label();
            labelCategory = new Label();
            labelProducts = new Label();
            textBoxFilter = new TextBox();
            comboBoxSort = new ComboBox();
            dataGridViewCategories = new DataGridView();
            categoryIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoryNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoryBindingSource = new BindingSource(components);
            productBindingSource1 = new BindingSource(components);
            productBindingSource = new BindingSource(components);
            labelFilterResult = new Label();
            dataGridViewProducts = new DataGridView();
            productNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            priceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCategories).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).BeginInit();
            SuspendLayout();
            // 
            // LabelFilter
            // 
            LabelFilter.AutoSize = true;
            LabelFilter.Location = new Point(46, 33);
            LabelFilter.Name = "LabelFilter";
            LabelFilter.Size = new Size(120, 15);
            LabelFilter.TabIndex = 0;
            LabelFilter.Text = "Филтриране по име:";
            // 
            // labelSort
            // 
            labelSort.AutoSize = true;
            labelSort.Location = new Point(46, 74);
            labelSort.Name = "labelSort";
            labelSort.Size = new Size(87, 15);
            labelSort.TabIndex = 1;
            labelSort.Text = "Сортиране по:";
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(46, 132);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(64, 15);
            labelCategory.TabIndex = 2;
            labelCategory.Text = "Категории";
            // 
            // labelProducts
            // 
            labelProducts.AutoSize = true;
            labelProducts.Location = new Point(355, 132);
            labelProducts.Name = "labelProducts";
            labelProducts.Size = new Size(60, 15);
            labelProducts.TabIndex = 3;
            labelProducts.Text = "Продукти";
            // 
            // textBoxFilter
            // 
            textBoxFilter.Location = new Point(172, 30);
            textBoxFilter.Name = "textBoxFilter";
            textBoxFilter.Size = new Size(174, 23);
            textBoxFilter.TabIndex = 4;
            textBoxFilter.TextChanged += textBoxFilter_TextChanged;
            // 
            // comboBoxSort
            // 
            comboBoxSort.FormattingEnabled = true;
            comboBoxSort.Items.AddRange(new object[] { "Име (А->Я)", "Име (Я->А)" });
            comboBoxSort.Location = new Point(172, 71);
            comboBoxSort.Name = "comboBoxSort";
            comboBoxSort.Size = new Size(174, 23);
            comboBoxSort.TabIndex = 5;
            comboBoxSort.SelectedIndexChanged += SortSelectedIndexChanged;
            // 
            // dataGridViewCategories
            // 
            dataGridViewCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dataGridViewCategories.AutoGenerateColumns = false;
            dataGridViewCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCategories.Columns.AddRange(new DataGridViewColumn[] { categoryIdDataGridViewTextBoxColumn, categoryNameDataGridViewTextBoxColumn });
            dataGridViewCategories.DataSource = categoryBindingSource;
            dataGridViewCategories.Location = new Point(46, 150);
            dataGridViewCategories.Name = "dataGridViewCategories";
            dataGridViewCategories.Size = new Size(300, 300);
            dataGridViewCategories.TabIndex = 6;
            dataGridViewCategories.SelectionChanged += categories_SelectionChanged;
            // 
            // categoryIdDataGridViewTextBoxColumn
            // 
            categoryIdDataGridViewTextBoxColumn.DataPropertyName = "CategoryId";
            categoryIdDataGridViewTextBoxColumn.HeaderText = "Id";
            categoryIdDataGridViewTextBoxColumn.Name = "categoryIdDataGridViewTextBoxColumn";
            categoryIdDataGridViewTextBoxColumn.ReadOnly = true;
            categoryIdDataGridViewTextBoxColumn.Width = 50;
            // 
            // categoryNameDataGridViewTextBoxColumn
            // 
            categoryNameDataGridViewTextBoxColumn.DataPropertyName = "CategoryName";
            categoryNameDataGridViewTextBoxColumn.HeaderText = "Име";
            categoryNameDataGridViewTextBoxColumn.Name = "categoryNameDataGridViewTextBoxColumn";
            categoryNameDataGridViewTextBoxColumn.Width = 200;
            // 
            // categoryBindingSource
            // 
            categoryBindingSource.DataSource = typeof(Data.Models.Category);
            // 
            // productBindingSource1
            // 
            productBindingSource1.DataSource = typeof(Data.Models.Product);
            // 
            // productBindingSource
            // 
            productBindingSource.DataSource = typeof(Data.Models.Product);
            // 
            // labelFilterResult
            // 
            labelFilterResult.AutoSize = true;
            labelFilterResult.ForeColor = Color.ForestGreen;
            labelFilterResult.Location = new Point(355, 33);
            labelFilterResult.Name = "labelFilterResult";
            labelFilterResult.Size = new Size(140, 15);
            labelFilterResult.TabIndex = 8;
            labelFilterResult.Text = "Резултат от филтриране";
            labelFilterResult.Visible = false;
            // 
            // dataGridViewProducts
            // 
            dataGridViewProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dataGridViewProducts.AutoGenerateColumns = false;
            dataGridViewProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProducts.Columns.AddRange(new DataGridViewColumn[] { productNameDataGridViewTextBoxColumn, priceDataGridViewTextBoxColumn });
            dataGridViewProducts.DataSource = productBindingSource;
            dataGridViewProducts.Location = new Point(355, 150);
            dataGridViewProducts.Name = "dataGridViewProducts";
            dataGridViewProducts.Size = new Size(300, 300);
            dataGridViewProducts.TabIndex = 9;
            // 
            // productNameDataGridViewTextBoxColumn
            // 
            productNameDataGridViewTextBoxColumn.DataPropertyName = "ProductName";
            productNameDataGridViewTextBoxColumn.HeaderText = "Име";
            productNameDataGridViewTextBoxColumn.Name = "productNameDataGridViewTextBoxColumn";
            productNameDataGridViewTextBoxColumn.Width = 200;
            // 
            // priceDataGridViewTextBoxColumn
            // 
            priceDataGridViewTextBoxColumn.DataPropertyName = "Price";
            priceDataGridViewTextBoxColumn.HeaderText = "Цена";
            priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            priceDataGridViewTextBoxColumn.Width = 50;
            // 
            // FormShop
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(701, 485);
            Controls.Add(dataGridViewProducts);
            Controls.Add(labelFilterResult);
            Controls.Add(dataGridViewCategories);
            Controls.Add(comboBoxSort);
            Controls.Add(textBoxFilter);
            Controls.Add(labelProducts);
            Controls.Add(labelCategory);
            Controls.Add(labelSort);
            Controls.Add(LabelFilter);
            Name = "FormShop";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Магазин";
            Load += FormShop_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewCategories).EndInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)productBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)productBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LabelFilter;
        private Label labelSort;
        private Label labelCategory;
        private Label labelProducts;
        private TextBox textBoxFilter;
        private ComboBox comboBoxSort;
        private DataGridView dataGridViewCategories;
        private BindingSource categoryBindingSource;
        private DataGridViewTextBoxColumn categoryIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn categoryNameDataGridViewTextBoxColumn;
        private BindingSource productBindingSource;
        private Label labelFilterResult;
        private BindingSource productBindingSource1;
        private DataGridView dataGridViewProducts;
        private DataGridViewTextBoxColumn productNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
    }
}
