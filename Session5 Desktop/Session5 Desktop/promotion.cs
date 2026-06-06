using Session5_Desktop.models;
using System.Text.Json;

namespace Session5_Desktop
{
    public partial class promotion : Form
    {
        public static List<models.Promotion> list = new List<models.Promotion>();
        private Promotion editPromotion;
        int currentId;
        public promotion()
        {
            InitializeComponent();
            _ = loadtable();
        }

        public async Task loadtable()
        {
            list = await helper.get<List<models.Promotion>>("promotions");
            dataGridView1.DataSource = list;

            var type = list.Select(x => x.DiscountType).Distinct().ToList();
            comboBox1.DataSource = type;

            var filter = await helper.get<List<Product>>("products");
            var product = filter.Select(x => x.ProductName).Distinct().ToList();
            listBox1.DataSource = product;
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                e.Value = "Edit";
            }
            else if (e.ColumnIndex == 1)
            {
                e.Value = "Delete";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            numericUpDown2.Value = 0;
            numericUpDown3.Value = 0;
            listBox1.ClearSelected();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            numericUpDown1.Value = 0;

            label1.Text = "Add New Promotion";
            panel1.Visible = true;
        }

        private async void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            var filter = dataGridView1.Rows[e.RowIndex].DataBoundItem as models.Promotion;

            if (e.ColumnIndex == 0)
            {
                listBox1.ClearSelected();
                editPromotion = filter;

                currentId = filter.PromotionId;
                textBox1.Text = filter.PromotionName;
                comboBox1.Text = filter.DiscountType;
                numericUpDown3.Value = filter.DiscountValue;
                dateTimePicker1.Text = filter.StartDate.ToString();
                dateTimePicker2.Text = filter.EndDate.ToString();
                numericUpDown2.Value = filter.MinimumOrderValue ?? 0;
                numericUpDown1.Value = filter.Priority;
                foreach (var item in filter.ApplicableProducts.Split(","))
                {
                    int index = listBox1.Items.IndexOf(item.Trim());
                    if (index >= 0)
                    {
                        listBox1.SetSelected(index, true);
                    }
                }

                label1.Text = "Edit Promotion";
                panel1.Visible = true;
            }
            else if (e.ColumnIndex == 1)
            {
                if (MessageBox.Show("Sure want to delete?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var req = await helper.client.DeleteAsync($"deletePromotion/{filter.PromotionId}");
                    MessageBox.Show(req.IsSuccessStatusCode ? "Success" : "Failed");
                    panel1.Visible = false;
                    currentId = 0;
                    await loadtable();
                }
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Input can't be null", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select any type", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (numericUpDown3.Value == 0)
            {
                MessageBox.Show("Input can't be null", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (listBox1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select any product", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (numericUpDown1.Value == 0)
            {
                MessageBox.Show("Input can't be 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                var start = DateOnly.FromDateTime(dateTimePicker1.Value);
                var end = DateOnly.FromDateTime(dateTimePicker2.Value);
                var priority = Convert.ToInt32(numericUpDown1.Value);

                var product = listBox1.SelectedItems.Cast<string>().ToList();

                var conflict = list.Where(x => x.Priority == priority && x.PromotionId != currentId && 
                                          start <= x.EndDate && end >= x.StartDate && product.Any(p => x.ApplicableProducts.Split(',').Contains(p)))
                                    .Select(x => new ItemConflict
                                    {
                                        PromotionId = x.PromotionId,
                                        PromotionName = x.PromotionName,
                                        Product = x.ApplicableProducts,
                                        ExistingStart = x.StartDate,
                                        ExistingEnd = x.EndDate,
                                        NewStart = start,
                                        NewEnd = end,
                                        Priority = x.Priority
                                    }).ToList();

                if (conflict.Any())
                {
                    var data = new Promotion()
                    {
                        PromotionId = currentId,
                        PromotionName = textBox1.Text,
                        DiscountType = comboBox1.Text,
                        DiscountValue = Convert.ToInt32(numericUpDown3.Value),
                        ApplicableProducts = string.Join(",", listBox1.SelectedItems.Cast<string>()),
                        StartDate = DateOnly.FromDateTime(dateTimePicker1.Value),
                        EndDate = DateOnly.FromDateTime(dateTimePicker2.Value),
                        MinimumOrderValue = numericUpDown2.Value,
                        Priority = Convert.ToInt32(numericUpDown1.Value)
                    };
                    Conflict con = new Conflict(conflict, data);
                    con.ShowDialog();
                    return;
                }

                if (currentId == 0)
                {
                    var data = new models.Promotion
                    {
                        PromotionName = textBox1.Text,
                        DiscountType = comboBox1.Text,
                        DiscountValue = Convert.ToInt32(numericUpDown3.Value),
                        ApplicableProducts = string.Join(",", listBox1.SelectedItems.Cast<string>()),
                        StartDate = DateOnly.FromDateTime(dateTimePicker1.Value),
                        EndDate = DateOnly.FromDateTime(dateTimePicker2.Value),
                        MinimumOrderValue = Convert.ToInt32(numericUpDown2.Value),
                        Priority = Convert.ToInt32(numericUpDown1.Value)
                    };
                    var addPro = await helper.post<models.Promotion>("newPromotion", data);

                    if (addPro != null)
                    {
                        MessageBox.Show("Added Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        textBox1.Clear();
                        numericUpDown2.Value = 0;
                        numericUpDown3.Value = 0;
                        listBox1.ClearSelected();
                        comboBox1.SelectedIndex = -1;
                        dateTimePicker1.Value = DateTime.Now;
                        dateTimePicker2.Value = DateTime.Now;
                        numericUpDown1.Value = 0;
                        await loadtable();
                        return;
                    }
                    MessageBox.Show("Failed to add", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    var data = new models.Promotion
                    {
                        PromotionId = currentId,
                        PromotionName = textBox1.Text,
                        DiscountType = comboBox1.Text,
                        DiscountValue = Convert.ToInt32(numericUpDown3.Value),
                        ApplicableProducts = string.Join(",", listBox1.SelectedItems.Cast<string>()),
                        StartDate = DateOnly.FromDateTime(dateTimePicker1.Value),
                        EndDate = DateOnly.FromDateTime(dateTimePicker2.Value),
                        MinimumOrderValue = Convert.ToInt32(numericUpDown2.Value),
                        Priority = Convert.ToInt32(numericUpDown1.Value)
                    };
                    var editItem = await helper.put<models.Promotion>("editPromotion", data);

                    if (editItem != null)
                    {
                        MessageBox.Show("Edit Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await loadtable();
                        return;
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Discard Changes/Add?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                panel1.Visible = false;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Loyalty f2 = new Loyalty();
            f2.Show();
        }
    }
}
