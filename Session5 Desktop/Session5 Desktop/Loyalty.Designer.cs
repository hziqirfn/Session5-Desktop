namespace Session5_Desktop
{
    partial class Loyalty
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
            components = new System.ComponentModel.Container();
            textBox1 = new TextBox();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            customerIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            firstNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            lastNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            emailDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            membershipStatusDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            totalSpendingDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            loyaltyCustomerBindingSource = new BindingSource(components);
            button1 = new Button();
            button2 = new Button();
            label2 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            dataGridView2 = new DataGridView();
            orderDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            totalAmountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            orderBindingSource = new BindingSource(components);
            label18 = new Label();
            button7 = new Button();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            button6 = new Button();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label10 = new Label();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            label8 = new Label();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            numericUpDown1 = new NumericUpDown();
            label3 = new Label();
            label19 = new Label();
            panel3 = new Panel();
            button11 = new Button();
            button10 = new Button();
            button9 = new Button();
            button8 = new Button();
            label20 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)loyaltyCustomerBindingSource).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)orderBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 56);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(448, 31);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 19);
            label1.Name = "label1";
            label1.Size = new Size(232, 25);
            label1.TabIndex = 1;
            label1.Text = "Search by Id, name or email";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { customerIdDataGridViewTextBoxColumn, firstNameDataGridViewTextBoxColumn, lastNameDataGridViewTextBoxColumn, emailDataGridViewTextBoxColumn, membershipStatusDataGridViewTextBoxColumn, Column1, totalSpendingDataGridViewTextBoxColumn });
            dataGridView1.DataSource = loyaltyCustomerBindingSource;
            dataGridView1.Location = new Point(12, 109);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(765, 390);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.ColumnHeaderMouseClick += dataGridView1_ColumnHeaderMouseClick;
            // 
            // customerIdDataGridViewTextBoxColumn
            // 
            customerIdDataGridViewTextBoxColumn.DataPropertyName = "CustomerId";
            customerIdDataGridViewTextBoxColumn.HeaderText = "CustomerId";
            customerIdDataGridViewTextBoxColumn.MinimumWidth = 8;
            customerIdDataGridViewTextBoxColumn.Name = "customerIdDataGridViewTextBoxColumn";
            customerIdDataGridViewTextBoxColumn.ReadOnly = true;
            customerIdDataGridViewTextBoxColumn.Width = 150;
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            firstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName";
            firstNameDataGridViewTextBoxColumn.HeaderText = "FirstName";
            firstNameDataGridViewTextBoxColumn.MinimumWidth = 8;
            firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            firstNameDataGridViewTextBoxColumn.ReadOnly = true;
            firstNameDataGridViewTextBoxColumn.Width = 150;
            // 
            // lastNameDataGridViewTextBoxColumn
            // 
            lastNameDataGridViewTextBoxColumn.DataPropertyName = "LastName";
            lastNameDataGridViewTextBoxColumn.HeaderText = "LastName";
            lastNameDataGridViewTextBoxColumn.MinimumWidth = 8;
            lastNameDataGridViewTextBoxColumn.Name = "lastNameDataGridViewTextBoxColumn";
            lastNameDataGridViewTextBoxColumn.ReadOnly = true;
            lastNameDataGridViewTextBoxColumn.Width = 150;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            emailDataGridViewTextBoxColumn.HeaderText = "Email";
            emailDataGridViewTextBoxColumn.MinimumWidth = 8;
            emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            emailDataGridViewTextBoxColumn.ReadOnly = true;
            emailDataGridViewTextBoxColumn.Width = 150;
            // 
            // membershipStatusDataGridViewTextBoxColumn
            // 
            membershipStatusDataGridViewTextBoxColumn.DataPropertyName = "MembershipStatus";
            membershipStatusDataGridViewTextBoxColumn.HeaderText = "MembershipStatus";
            membershipStatusDataGridViewTextBoxColumn.MinimumWidth = 8;
            membershipStatusDataGridViewTextBoxColumn.Name = "membershipStatusDataGridViewTextBoxColumn";
            membershipStatusDataGridViewTextBoxColumn.ReadOnly = true;
            membershipStatusDataGridViewTextBoxColumn.Width = 150;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "Points";
            Column1.HeaderText = "Loyalty Points";
            Column1.MinimumWidth = 8;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 150;
            // 
            // totalSpendingDataGridViewTextBoxColumn
            // 
            totalSpendingDataGridViewTextBoxColumn.DataPropertyName = "TotalSpending";
            totalSpendingDataGridViewTextBoxColumn.HeaderText = "TotalSpending";
            totalSpendingDataGridViewTextBoxColumn.MinimumWidth = 8;
            totalSpendingDataGridViewTextBoxColumn.Name = "totalSpendingDataGridViewTextBoxColumn";
            totalSpendingDataGridViewTextBoxColumn.ReadOnly = true;
            totalSpendingDataGridViewTextBoxColumn.Width = 150;
            // 
            // loyaltyCustomerBindingSource
            // 
            loyaltyCustomerBindingSource.DataSource = typeof(models.LoyaltyCustomer);
            // 
            // button1
            // 
            button1.Location = new Point(185, 520);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 3;
            button1.Text = "Previous";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(458, 520);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 4;
            button2.Text = "Next";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(323, 525);
            label2.Name = "label2";
            label2.Size = new Size(87, 25);
            label2.TabIndex = 5;
            label2.Text = "Page 1 of";
            // 
            // panel1
            // 
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(numericUpDown1);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(777, 19);
            panel1.Name = "panel1";
            panel1.Size = new Size(489, 786);
            panel1.TabIndex = 6;
            panel1.Visible = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView2);
            panel2.Controls.Add(label18);
            panel2.Controls.Add(button7);
            panel2.Controls.Add(label17);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(label15);
            panel2.Location = new Point(23, 437);
            panel2.Name = "panel2";
            panel2.Size = new Size(446, 334);
            panel2.TabIndex = 20;
            panel2.Visible = false;
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { orderDateDataGridViewTextBoxColumn, totalAmountDataGridViewTextBoxColumn, Column3, Column2 });
            dataGridView2.DataSource = orderBindingSource;
            dataGridView2.Location = new Point(13, 42);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.Size = new Size(416, 207);
            dataGridView2.TabIndex = 23;
            dataGridView2.CellFormatting += dataGridView2_CellFormatting;
            // 
            // orderDateDataGridViewTextBoxColumn
            // 
            orderDateDataGridViewTextBoxColumn.DataPropertyName = "OrderDate";
            orderDateDataGridViewTextBoxColumn.HeaderText = "Order Date";
            orderDateDataGridViewTextBoxColumn.MinimumWidth = 8;
            orderDateDataGridViewTextBoxColumn.Name = "orderDateDataGridViewTextBoxColumn";
            orderDateDataGridViewTextBoxColumn.ReadOnly = true;
            orderDateDataGridViewTextBoxColumn.Width = 150;
            // 
            // totalAmountDataGridViewTextBoxColumn
            // 
            totalAmountDataGridViewTextBoxColumn.DataPropertyName = "TotalAmount";
            totalAmountDataGridViewTextBoxColumn.HeaderText = "Total Amount";
            totalAmountDataGridViewTextBoxColumn.MinimumWidth = 8;
            totalAmountDataGridViewTextBoxColumn.Name = "totalAmountDataGridViewTextBoxColumn";
            totalAmountDataGridViewTextBoxColumn.ReadOnly = true;
            totalAmountDataGridViewTextBoxColumn.Width = 150;
            // 
            // Column3
            // 
            Column3.HeaderText = "Points Earned";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 150;
            // 
            // Column2
            // 
            Column2.HeaderText = "Bonus Points";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 150;
            // 
            // orderBindingSource
            // 
            orderBindingSource.DataSource = typeof(models.Order);
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.Location = new Point(121, 258);
            label18.Name = "label18";
            label18.Size = new Size(28, 25);
            label18.TabIndex = 22;
            label18.Text = "....";
            // 
            // button7
            // 
            button7.Location = new Point(13, 292);
            button7.Name = "button7";
            button7.Size = new Size(149, 34);
            button7.TabIndex = 21;
            button7.Text = "Confirm Update";
            button7.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(17, 258);
            label17.Name = "label17";
            label17.Size = new Size(106, 25);
            label17.TabIndex = 20;
            label17.Text = "Total Points:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(19, 461);
            label16.Name = "label16";
            label16.Size = new Size(182, 28);
            label16.TabIndex = 19;
            label16.Text = "Points Breakdown";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(5, 3);
            label15.Name = "label15";
            label15.Size = new Size(182, 28);
            label15.TabIndex = 19;
            label15.Text = "Points Breakdown";
            // 
            // button6
            // 
            button6.Location = new Point(23, 384);
            button6.Name = "button6";
            button6.Size = new Size(162, 34);
            button6.TabIndex = 18;
            button6.Text = "Redeem Rewards";
            button6.UseVisualStyleBackColor = true;
            button6.Visible = false;
            button6.Click += button6_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(210, 251);
            label11.Name = "label11";
            label11.Size = new Size(28, 25);
            label11.TabIndex = 17;
            label11.Text = "....";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(210, 208);
            label12.Name = "label12";
            label12.Size = new Size(28, 25);
            label12.TabIndex = 16;
            label12.Text = "....";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(210, 160);
            label13.Name = "label13";
            label13.Size = new Size(28, 25);
            label13.TabIndex = 15;
            label13.Text = "....";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(212, 109);
            label14.Name = "label14";
            label14.Size = new Size(28, 25);
            label14.TabIndex = 14;
            label14.Text = "....";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(212, 61);
            label10.Name = "label10";
            label10.Size = new Size(28, 25);
            label10.TabIndex = 13;
            label10.Text = "....";
            // 
            // button5
            // 
            button5.Location = new Point(290, 337);
            button5.Name = "button5";
            button5.Size = new Size(162, 34);
            button5.TabIndex = 12;
            button5.Text = "Recalculate Points";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Location = new Point(172, 337);
            button4.Name = "button4";
            button4.Size = new Size(112, 34);
            button4.TabIndex = 11;
            button4.Text = "Cancel";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(23, 337);
            button3.Name = "button3";
            button3.Size = new Size(138, 34);
            button3.TabIndex = 7;
            button3.Text = "Save Changes";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(21, 292);
            label8.Name = "label8";
            label8.Size = new Size(125, 25);
            label8.TabIndex = 10;
            label8.Text = "Loyalty Points:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(19, 251);
            label9.Name = "label9";
            label9.Size = new Size(169, 25);
            label9.TabIndex = 9;
            label9.Text = "Membership Status:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(19, 208);
            label7.Name = "label7";
            label7.Size = new Size(58, 25);
            label7.TabIndex = 8;
            label7.Text = "Email:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(19, 160);
            label6.Name = "label6";
            label6.Size = new Size(99, 25);
            label6.TabIndex = 7;
            label6.Text = "Last Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(21, 109);
            label5.Name = "label5";
            label5.Size = new Size(101, 25);
            label5.TabIndex = 6;
            label5.Text = "First Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(19, 61);
            label4.Name = "label4";
            label4.Size = new Size(114, 25);
            label4.TabIndex = 5;
            label4.Text = "Customer Id:";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(210, 290);
            numericUpDown1.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(101, 31);
            numericUpDown1.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(19, 10);
            label3.Name = "label3";
            label3.Size = new Size(174, 28);
            label3.TabIndex = 3;
            label3.Text = "Customer Details";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.Location = new Point(19, 17);
            label19.Name = "label19";
            label19.Size = new Size(190, 30);
            label19.TabIndex = 0;
            label19.Text = "Redeem Rewards";
            // 
            // panel3
            // 
            panel3.Controls.Add(button11);
            panel3.Controls.Add(button10);
            panel3.Controls.Add(button9);
            panel3.Controls.Add(button8);
            panel3.Controls.Add(label20);
            panel3.Controls.Add(label19);
            panel3.Location = new Point(323, 238);
            panel3.Name = "panel3";
            panel3.Size = new Size(639, 227);
            panel3.TabIndex = 21;
            panel3.Visible = false;
            // 
            // button11
            // 
            button11.Location = new Point(428, 165);
            button11.Name = "button11";
            button11.Size = new Size(112, 34);
            button11.TabIndex = 5;
            button11.Text = "Cancel";
            button11.UseVisualStyleBackColor = true;
            button11.Click += button11_Click;
            // 
            // button10
            // 
            button10.Location = new Point(33, 165);
            button10.Name = "button10";
            button10.Size = new Size(287, 34);
            button10.TabIndex = 4;
            button10.Text = "Upgrade to the next membership tier";
            button10.UseVisualStyleBackColor = true;
            button10.Visible = false;
            button10.Click += button10_Click;
            // 
            // button9
            // 
            button9.Location = new Point(342, 118);
            button9.Name = "button9";
            button9.Size = new Size(273, 34);
            button9.TabIndex = 3;
            button9.Text = "10% discount on next purchase";
            button9.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Location = new Point(25, 118);
            button8.Name = "button8";
            button8.Size = new Size(299, 34);
            button8.TabIndex = 2;
            button8.Text = "5 euros discount on next purchase";
            button8.UseVisualStyleBackColor = true;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label20.Location = new Point(19, 59);
            label20.Name = "label20";
            label20.Size = new Size(207, 25);
            label20.TabIndex = 1;
            label20.Text = "Choose a reward option:";
            // 
            // Loyalty
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1272, 817);
            Controls.Add(panel3);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(panel1);
            Name = "Loyalty";
            Text = "Belle Croissant Lyonnais - Loyalty Management";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)loyaltyCustomerBindingSource).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)orderBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn customerIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn lastNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn membershipStatusDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn totalSpendingDataGridViewTextBoxColumn;
        private Button button1;
        private Button button2;
        private Label label2;
        private BindingSource loyaltyCustomerBindingSource;
        private Panel panel1;
        private NumericUpDown numericUpDown1;
        private Label label3;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label10;
        private Button button5;
        private Button button4;
        private Button button3;
        private Label label8;
        private Label label9;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Button button6;
        private Panel panel2;
        private Label label17;
        private Label label16;
        private Label label15;
        private DataGridView dataGridView2;
        private Label label18;
        private Button button7;
        private BindingSource orderBindingSource;
        private DataGridViewTextBoxColumn orderDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalAmountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column2;
        private Label label19;
        private Panel panel3;
        private Button button11;
        private Button button10;
        private Button button9;
        private Button button8;
        private Label label20;
    }
}