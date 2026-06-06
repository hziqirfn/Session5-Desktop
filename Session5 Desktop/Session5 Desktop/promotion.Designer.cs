namespace Session5_Desktop
{
    partial class promotion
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
            dataGridView1 = new DataGridView();
            Action1 = new DataGridViewLinkColumn();
            Action2 = new DataGridViewLinkColumn();
            promotionIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            promotionNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            discountTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            discountValueDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            applicableProductsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            startDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            endDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            minimumOrderValueDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            priorityDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            quantityBasedRulesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            quantityBasedRuleDetailsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            promotionBindingSource = new BindingSource(components);
            button1 = new Button();
            textBox1 = new TextBox();
            panel1 = new Panel();
            numericUpDown3 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            numericUpDown1 = new NumericUpDown();
            listBox1 = new ListBox();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            comboBox1 = new ComboBox();
            button3 = new Button();
            button2 = new Button();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)promotionBindingSource).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Action1, Action2, promotionIdDataGridViewTextBoxColumn, promotionNameDataGridViewTextBoxColumn, discountTypeDataGridViewTextBoxColumn, discountValueDataGridViewTextBoxColumn, applicableProductsDataGridViewTextBoxColumn, startDateDataGridViewTextBoxColumn, endDateDataGridViewTextBoxColumn, minimumOrderValueDataGridViewTextBoxColumn, priorityDataGridViewTextBoxColumn, quantityBasedRulesDataGridViewTextBoxColumn, quantityBasedRuleDetailsDataGridViewTextBoxColumn });
            dataGridView1.DataSource = promotionBindingSource;
            dataGridView1.Location = new Point(11, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(875, 388);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            // 
            // Action1
            // 
            Action1.DataPropertyName = "PromotionId";
            Action1.HeaderText = "Action";
            Action1.MinimumWidth = 8;
            Action1.Name = "Action1";
            Action1.ReadOnly = true;
            Action1.Width = 150;
            // 
            // Action2
            // 
            Action2.DataPropertyName = "PromotionId";
            Action2.HeaderText = "";
            Action2.MinimumWidth = 8;
            Action2.Name = "Action2";
            Action2.ReadOnly = true;
            Action2.Width = 150;
            // 
            // promotionIdDataGridViewTextBoxColumn
            // 
            promotionIdDataGridViewTextBoxColumn.DataPropertyName = "PromotionId";
            promotionIdDataGridViewTextBoxColumn.HeaderText = "PromotionId";
            promotionIdDataGridViewTextBoxColumn.MinimumWidth = 8;
            promotionIdDataGridViewTextBoxColumn.Name = "promotionIdDataGridViewTextBoxColumn";
            promotionIdDataGridViewTextBoxColumn.ReadOnly = true;
            promotionIdDataGridViewTextBoxColumn.Visible = false;
            promotionIdDataGridViewTextBoxColumn.Width = 150;
            // 
            // promotionNameDataGridViewTextBoxColumn
            // 
            promotionNameDataGridViewTextBoxColumn.DataPropertyName = "PromotionName";
            promotionNameDataGridViewTextBoxColumn.HeaderText = "PromotionName";
            promotionNameDataGridViewTextBoxColumn.MinimumWidth = 8;
            promotionNameDataGridViewTextBoxColumn.Name = "promotionNameDataGridViewTextBoxColumn";
            promotionNameDataGridViewTextBoxColumn.ReadOnly = true;
            promotionNameDataGridViewTextBoxColumn.Width = 150;
            // 
            // discountTypeDataGridViewTextBoxColumn
            // 
            discountTypeDataGridViewTextBoxColumn.DataPropertyName = "DiscountType";
            discountTypeDataGridViewTextBoxColumn.HeaderText = "DiscountType";
            discountTypeDataGridViewTextBoxColumn.MinimumWidth = 8;
            discountTypeDataGridViewTextBoxColumn.Name = "discountTypeDataGridViewTextBoxColumn";
            discountTypeDataGridViewTextBoxColumn.ReadOnly = true;
            discountTypeDataGridViewTextBoxColumn.Width = 150;
            // 
            // discountValueDataGridViewTextBoxColumn
            // 
            discountValueDataGridViewTextBoxColumn.DataPropertyName = "DiscountValue";
            discountValueDataGridViewTextBoxColumn.HeaderText = "DiscountValue";
            discountValueDataGridViewTextBoxColumn.MinimumWidth = 8;
            discountValueDataGridViewTextBoxColumn.Name = "discountValueDataGridViewTextBoxColumn";
            discountValueDataGridViewTextBoxColumn.ReadOnly = true;
            discountValueDataGridViewTextBoxColumn.Width = 150;
            // 
            // applicableProductsDataGridViewTextBoxColumn
            // 
            applicableProductsDataGridViewTextBoxColumn.DataPropertyName = "ApplicableProducts";
            applicableProductsDataGridViewTextBoxColumn.HeaderText = "ApplicableProducts";
            applicableProductsDataGridViewTextBoxColumn.MinimumWidth = 8;
            applicableProductsDataGridViewTextBoxColumn.Name = "applicableProductsDataGridViewTextBoxColumn";
            applicableProductsDataGridViewTextBoxColumn.ReadOnly = true;
            applicableProductsDataGridViewTextBoxColumn.Width = 150;
            // 
            // startDateDataGridViewTextBoxColumn
            // 
            startDateDataGridViewTextBoxColumn.DataPropertyName = "StartDate";
            startDateDataGridViewTextBoxColumn.HeaderText = "StartDate";
            startDateDataGridViewTextBoxColumn.MinimumWidth = 8;
            startDateDataGridViewTextBoxColumn.Name = "startDateDataGridViewTextBoxColumn";
            startDateDataGridViewTextBoxColumn.ReadOnly = true;
            startDateDataGridViewTextBoxColumn.Width = 150;
            // 
            // endDateDataGridViewTextBoxColumn
            // 
            endDateDataGridViewTextBoxColumn.DataPropertyName = "EndDate";
            endDateDataGridViewTextBoxColumn.HeaderText = "EndDate";
            endDateDataGridViewTextBoxColumn.MinimumWidth = 8;
            endDateDataGridViewTextBoxColumn.Name = "endDateDataGridViewTextBoxColumn";
            endDateDataGridViewTextBoxColumn.ReadOnly = true;
            endDateDataGridViewTextBoxColumn.Width = 150;
            // 
            // minimumOrderValueDataGridViewTextBoxColumn
            // 
            minimumOrderValueDataGridViewTextBoxColumn.DataPropertyName = "MinimumOrderValue";
            minimumOrderValueDataGridViewTextBoxColumn.HeaderText = "MinimumOrderValue";
            minimumOrderValueDataGridViewTextBoxColumn.MinimumWidth = 8;
            minimumOrderValueDataGridViewTextBoxColumn.Name = "minimumOrderValueDataGridViewTextBoxColumn";
            minimumOrderValueDataGridViewTextBoxColumn.ReadOnly = true;
            minimumOrderValueDataGridViewTextBoxColumn.Width = 150;
            // 
            // priorityDataGridViewTextBoxColumn
            // 
            priorityDataGridViewTextBoxColumn.DataPropertyName = "Priority";
            priorityDataGridViewTextBoxColumn.HeaderText = "Priority";
            priorityDataGridViewTextBoxColumn.MinimumWidth = 8;
            priorityDataGridViewTextBoxColumn.Name = "priorityDataGridViewTextBoxColumn";
            priorityDataGridViewTextBoxColumn.ReadOnly = true;
            priorityDataGridViewTextBoxColumn.Width = 150;
            // 
            // quantityBasedRulesDataGridViewTextBoxColumn
            // 
            quantityBasedRulesDataGridViewTextBoxColumn.DataPropertyName = "QuantityBasedRules";
            quantityBasedRulesDataGridViewTextBoxColumn.HeaderText = "QuantityBasedRules";
            quantityBasedRulesDataGridViewTextBoxColumn.MinimumWidth = 8;
            quantityBasedRulesDataGridViewTextBoxColumn.Name = "quantityBasedRulesDataGridViewTextBoxColumn";
            quantityBasedRulesDataGridViewTextBoxColumn.ReadOnly = true;
            quantityBasedRulesDataGridViewTextBoxColumn.Width = 150;
            // 
            // quantityBasedRuleDetailsDataGridViewTextBoxColumn
            // 
            quantityBasedRuleDetailsDataGridViewTextBoxColumn.DataPropertyName = "QuantityBasedRuleDetails";
            quantityBasedRuleDetailsDataGridViewTextBoxColumn.HeaderText = "QuantityBasedRuleDetails";
            quantityBasedRuleDetailsDataGridViewTextBoxColumn.MinimumWidth = 8;
            quantityBasedRuleDetailsDataGridViewTextBoxColumn.Name = "quantityBasedRuleDetailsDataGridViewTextBoxColumn";
            quantityBasedRuleDetailsDataGridViewTextBoxColumn.ReadOnly = true;
            quantityBasedRuleDetailsDataGridViewTextBoxColumn.Width = 150;
            // 
            // promotionBindingSource
            // 
            promotionBindingSource.DataSource = typeof(models.Promotion);
            // 
            // button1
            // 
            button1.Location = new Point(11, 419);
            button1.Name = "button1";
            button1.Size = new Size(200, 35);
            button1.TabIndex = 1;
            button1.Text = "Add New Promotion";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(206, 64);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(360, 31);
            textBox1.TabIndex = 13;
            // 
            // panel1
            // 
            panel1.Controls.Add(numericUpDown3);
            panel1.Controls.Add(numericUpDown2);
            panel1.Controls.Add(numericUpDown1);
            panel1.Controls.Add(listBox1);
            panel1.Controls.Add(dateTimePicker2);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBox1);
            panel1.Location = new Point(1, 460);
            panel1.Name = "panel1";
            panel1.Size = new Size(604, 561);
            panel1.TabIndex = 19;
            panel1.Visible = false;
            // 
            // numericUpDown3
            // 
            numericUpDown3.Location = new Point(206, 172);
            numericUpDown3.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(360, 31);
            numericUpDown3.TabIndex = 38;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(206, 407);
            numericUpDown2.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(360, 31);
            numericUpDown2.TabIndex = 37;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(206, 459);
            numericUpDown1.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(360, 31);
            numericUpDown1.TabIndex = 36;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.HorizontalScrollbar = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(206, 214);
            listBox1.Name = "listBox1";
            listBox1.SelectionMode = SelectionMode.MultiSimple;
            listBox1.Size = new Size(360, 79);
            listBox1.TabIndex = 35;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(206, 353);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(360, 31);
            dateTimePicker2.TabIndex = 34;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(206, 299);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(360, 31);
            dateTimePicker1.TabIndex = 33;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(206, 119);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(360, 33);
            comboBox1.TabIndex = 32;
            // 
            // button3
            // 
            button3.Location = new Point(194, 512);
            button3.Name = "button3";
            button3.Size = new Size(133, 35);
            button3.TabIndex = 29;
            button3.Text = "Cancel";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(12, 512);
            button2.Name = "button2";
            button2.Size = new Size(117, 35);
            button2.TabIndex = 28;
            button2.Text = "Save";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(8, 459);
            label9.Name = "label9";
            label9.Size = new Size(72, 25);
            label9.TabIndex = 27;
            label9.Text = "Priority:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(8, 407);
            label8.Name = "label8";
            label8.Size = new Size(190, 25);
            label8.TabIndex = 26;
            label8.Text = "Minimum Order Value:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(8, 352);
            label7.Name = "label7";
            label7.Size = new Size(88, 25);
            label7.TabIndex = 25;
            label7.Text = "End Date:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(8, 298);
            label6.Name = "label6";
            label6.Size = new Size(94, 25);
            label6.TabIndex = 24;
            label6.Text = "Start Date:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 250);
            label5.Name = "label5";
            label5.Size = new Size(174, 25);
            label5.TabIndex = 23;
            label5.Text = "Applicable Products:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 174);
            label4.Name = "label4";
            label4.Size = new Size(133, 25);
            label4.TabIndex = 22;
            label4.Text = "Discount Value:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 119);
            label3.Name = "label3";
            label3.Size = new Size(128, 25);
            label3.TabIndex = 21;
            label3.Text = "Discount Type:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 64);
            label2.Name = "label2";
            label2.Size = new Size(153, 25);
            label2.TabIndex = 20;
            label2.Text = "Promotion Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(63, 25);
            label1.TabIndex = 19;
            label1.Text = "label1";
            // 
            // button4
            // 
            button4.Location = new Point(684, 420);
            button4.Name = "button4";
            button4.Size = new Size(202, 34);
            button4.TabIndex = 20;
            button4.Text = "Loyalty Management";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // promotion
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(898, 1021);
            Controls.Add(button4);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "promotion";
            Text = "Belle Croissant Lyonnais - Promotion Management";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)promotionBindingSource).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private BindingSource promotionBindingSource;
        private Button button1;
        private DataGridViewLinkColumn Action1;
        private DataGridViewLinkColumn Action2;
        private DataGridViewTextBoxColumn promotionIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn promotionNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn discountTypeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn discountValueDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn applicableProductsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn startDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn endDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn minimumOrderValueDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn priorityDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn quantityBasedRulesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn quantityBasedRuleDetailsDataGridViewTextBoxColumn;
        private TextBox textBox1;
        private Panel panel1;
        private NumericUpDown numericUpDown1;
        private ListBox listBox1;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox1;
        private Button button3;
        private Button button2;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button button4;
        private NumericUpDown numericUpDown3;
        private NumericUpDown numericUpDown2;
    }
}
