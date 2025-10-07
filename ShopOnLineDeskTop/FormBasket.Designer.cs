namespace ShopOnLineDeskTop
{
    partial class FormBasket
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
            this.dataGridBasket = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnAdd = new System.Windows.Forms.DataGridViewButtonColumn();
            this.ColumnDecrease = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridBasket)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridBasket
            // 
            this.dataGridBasket.AllowUserToDeleteRows = false;
            this.dataGridBasket.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridBasket.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.ColumnName,
            this.ColumnPrice,
            this.ColumnCount,
            this.ColumnAdd,
            this.ColumnDecrease});
            this.dataGridBasket.Location = new System.Drawing.Point(64, 64);
            this.dataGridBasket.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridBasket.Name = "dataGridBasket";
            this.dataGridBasket.ReadOnly = true;
            this.dataGridBasket.RowHeadersWidth = 49;
            this.dataGridBasket.Size = new System.Drawing.Size(747, 185);
            this.dataGridBasket.TabIndex = 0;
            this.dataGridBasket.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridBasket_CellContentClick);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(311, 346);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "ID";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 120;
            // 
            // ColumnName
            // 
            this.ColumnName.HeaderText = "Продукт";
            this.ColumnName.MinimumWidth = 6;
            this.ColumnName.Name = "ColumnName";
            this.ColumnName.ReadOnly = true;
            this.ColumnName.Width = 120;
            // 
            // ColumnPrice
            // 
            this.ColumnPrice.HeaderText = "Цена";
            this.ColumnPrice.MinimumWidth = 6;
            this.ColumnPrice.Name = "ColumnPrice";
            this.ColumnPrice.ReadOnly = true;
            this.ColumnPrice.Width = 120;
            // 
            // ColumnCount
            // 
            this.ColumnCount.HeaderText = "Количество";
            this.ColumnCount.MinimumWidth = 6;
            this.ColumnCount.Name = "ColumnCount";
            this.ColumnCount.ReadOnly = true;
            this.ColumnCount.Width = 120;
            // 
            // ColumnAdd
            // 
            this.ColumnAdd.HeaderText = "+";
            this.ColumnAdd.MinimumWidth = 6;
            this.ColumnAdd.Name = "ColumnAdd";
            this.ColumnAdd.ReadOnly = true;
            this.ColumnAdd.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ColumnAdd.Text = "+";
            this.ColumnAdd.ToolTipText = "Увеличить количество";
            this.ColumnAdd.Width = 30;
            // 
            // ColumnDecrease
            // 
            this.ColumnDecrease.HeaderText = "-";
            this.ColumnDecrease.MinimumWidth = 6;
            this.ColumnDecrease.Name = "ColumnDecrease";
            this.ColumnDecrease.ReadOnly = true;
            this.ColumnDecrease.Text = "-";
            this.ColumnDecrease.ToolTipText = "Уменьшить количество";
            this.ColumnDecrease.Width = 30;
            // 
            // FormBasket
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(923, 554);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridBasket);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormBasket";
            this.Text = "Корзина";
            this.Load += new System.EventHandler(this.FormBasket_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridBasket)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridBasket;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCount;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnAdd;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnDecrease;
    }
}