using Session5_Desktop.models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Session5_Desktop
{
    public partial class Conflict : Form
    {
        private List<ItemConflict> conflict;
        private Promotion Pro;
        private ItemConflict selectConflict;
        int newPriority;

        public Conflict(List<ItemConflict> conflict, Promotion Pro)
        {
            InitializeComponent();
            this.conflict = conflict;
            this.Pro = Pro;
            product = Pro.ApplicableProducts;
            loadData();
        }

        private void loadData()
        {
            label3.Text = Pro.PromotionName;
            label5.Text = $"{Pro.DiscountType} {Pro.DiscountValue}%";
            label6.Text = Pro.ApplicableProducts;
            label8.Text = $"{Pro.StartDate} - {Pro.EndDate}";
            label10.Text = Pro.Priority.ToString();
        }

        private void Conflict_Load(object sender, EventArgs e)
        {
            var item2 = Pro.ApplicableProducts.Split(',').Select(x => x.Trim()).ToList();

            int count = 1;
            foreach (var items in conflict)
            {
                Panel pnl = new Panel();
                pnl.Width = 896;
                pnl.Height = 149;
                pnl.BorderStyle = BorderStyle.FixedSingle;

                RadioButton rb = new RadioButton();
                rb.Size = new Size(21, 20);
                rb.Location = new Point(12, 69);
                rb.AutoCheck = true;
                rb.CheckedChanged += Rb_CheckedChanged;
                rb.Tag = items;

                Label lbl = new Label();
                lbl.AutoSize = true;
                lbl.Location = new Point(45, 5);
                lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                Label lbl2 = new Label();
                lbl2.AutoSize = true;
                lbl2.Location = new Point(45, 30);

                var item = items.Product.Split(',').Select(x => x.Trim()).ToList();

                var clash = item.Intersect(item2).ToList();

                lbl.Text = $"Conflict {count}\n";

                lbl2.Text = $"Existing Promotion: {items.PromotionName}\n" +
                            $"Conflicting Product: {string.Join(",", clash)} \n" +
                            $"Date Range: {items.ExistingStart} - {items.ExistingEnd}\n" +
                            $"Priority: {items.Priority}";

                pnl.Controls.Add(rb);
                pnl.Controls.Add(lbl);
                pnl.Controls.Add(lbl2);
                flowLayoutPanel1.Controls.Add(pnl);

                count++;
            }
        }

        private void Rb_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton selected && selected.Checked)
            {
                foreach (Panel p in flowLayoutPanel1.Controls)
                {
                    foreach (Control c in p.Controls)
                    {
                        if (c is RadioButton rb && rb != selected)
                        {
                            rb.Checked = false;
                        }
                    }
                }
                selectConflict = selected.Tag as ItemConflict;
                button3.Enabled = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;

            var currentPro = Pro.ApplicableProducts.Split(',').Select(x => x.Trim()).ToList();
            var conflictPro = selectConflict.Product.Split(',').Select(x => x.Trim()).ToList();

            var check = currentPro.Intersect(conflictPro).ToList();

            if (check != null)
            {
                label37.Text = string.Join(",", check);
                label30.Text = string.Join(",", check);
            }

            label23.Text = Pro.PromotionName;
            label20.Text = $"{Pro.StartDate} - {Pro.EndDate}";
            label19.Text = Pro.Priority.ToString();
            label27.Text = selectConflict.PromotionName;
            label26.Text = $"{selectConflict.ExistingStart} - {selectConflict.ExistingEnd}";
            label22.Text = selectConflict.Priority.ToString();
            label32.Text = Pro.PromotionName;
            label33.Text = selectConflict.PromotionName;

            var minStart = new[]
            {
                Pro.StartDate,
                selectConflict.ExistingStart
            }.Min();

            var maxEnd = new[]
            {
                Pro.EndDate,
                selectConflict.ExistingEnd
            }.Max();

            label34.Text = minStart.ToString();
            label35.Text = maxEnd.ToString();

            var currentDate = DateTime.Today;
            var startPro = Pro.StartDate.ToDateTime(TimeOnly.MinValue);
            var endPro = Pro.EndDate.ToDateTime(TimeOnly.MinValue);
            double totalDay = (endPro - startPro).TotalDays;
            double passDay = (currentDate - startPro).TotalDays;

            int progress;

            if (currentDate <= startPro)
            {
                progress = 0;
            }
            else if (currentDate >= endPro)
            {
                progress = 100;
            }
            else
            {
                progress = (int)((passDay / totalDay) * 100);
            }
            progressBar1.Value = Math.Clamp(progress, 0, 100);

            var startCon = selectConflict.ExistingStart.ToDateTime(TimeOnly.MinValue);
            var endCon = selectConflict.ExistingEnd.ToDateTime(TimeOnly.MinValue);
            double Day = (endCon - startCon).TotalDays;
            double passDays = (currentDate - startCon).TotalDays;

            if (currentDate <= startCon)
            {
                progress = 0;
            }
            else if (currentDate >= endCon)
            {
                progress = 100;
            }
            else
            {
                progress = (int)((passDays / Day) * 100);
            }
            progressBar2.Value = Math.Clamp(progress, 0, 100);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage5;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage5;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage3;

            label40.Text = Pro.Priority.ToString();
            newPriority = (int)numericUpDown1.Value;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage4;

            label49.Text = $"{Pro.StartDate} - {Pro.EndDate}";

            int y = 380;

            foreach (var item in Pro.ApplicableProducts.Split(','))
            {
                CheckBox cb = new CheckBox();
                cb.AutoSize = true;
                cb.Location = new Point(22, y);
                cb.Text = item.ToString();
                cb.CheckedChanged += Cb_CheckedChanged;
                tabPage4.Controls.Add(cb);
                y += 35;
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage3;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage5;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage4;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure want to cancel the changes?", "Confirm", MessageBoxButtons.OKCancel);

            if (result == DialogResult.OK)
            {
                MessageBox.Show("No changes to database", "Information", MessageBoxButtons.OK);

                foreach (Panel p in flowLayoutPanel1.Controls)
                {
                    foreach (Control c in p.Controls)
                    {
                        if (c is RadioButton rb)
                        {
                            rb.Checked = false;
                        }
                    }
                }
                selectConflict = null;
                button3.Enabled = false;
                tabControl1.SelectedTab = tabPage1;
            }
        }

        private void validateStep4()
        {
            if (selectConflict == null) return;

            var startPro = startSelect ? start.ToDateTime(TimeOnly.MinValue) : Pro.StartDate.ToDateTime(TimeOnly.MinValue);
            var endPro = endSelect ? end.ToDateTime(TimeOnly.MinValue) : Pro.EndDate.ToDateTime(TimeOnly.MinValue);

            var startCon = selectConflict.ExistingStart.ToDateTime(TimeOnly.MinValue);
            var endCon = selectConflict.ExistingEnd.ToDateTime(TimeOnly.MinValue);

            bool date = startPro <= endCon && endPro >= startCon;

            var currentPro = product.Split(',').Select(x => x.Trim()).ToList();
            var conflictPro = selectConflict.Product.Split(',').Select(x => x.Trim()).ToList();

            var check = currentPro.Intersect(conflictPro).ToList();

            if (date && check.Any())
            {
                label54.Visible = false;
                button10.Enabled = false;
                return;
            }
            label54.Visible = true;
            button10.Enabled = true;
        }

        private DateOnly start;
        private DateOnly end;
        private string product;
        private bool startSelect = false;
        private bool endSelect = false;

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            start = DateOnly.FromDateTime(dateTimePicker1.Value);
            startSelect = true;
            validateStep4();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            end = DateOnly.FromDateTime(dateTimePicker2.Value);
            endSelect = true;
            validateStep4();
        }

        private void Cb_CheckedChanged(object? sender, EventArgs e)
        {
            var select = tabPage4.Controls.OfType<CheckBox>().Where(cb => !cb.Checked).Select(cb => cb.Text).ToList();

            product = string.Join(",", select);
            validateStep4();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage4)
            {
                validateStep4();
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage5;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Pro.Priority = (int)numericUpDown1.Value;

            if (startSelect)
            {
                Pro.StartDate = start;
            }

            if (endSelect)
            {
                Pro.EndDate = end;
            }

            if (product != null)
            {
                Pro.ApplicableProducts = product;
            }

            var save = helper.put<Promotion>("editPromotion", Pro);
            
            if (save == null)
            {
                MessageBox.Show("Update failed", "Error", MessageBoxButtons.OK);
                return;
            }
            MessageBox.Show("Save Successfully", "Success", MessageBoxButtons.OK);
            foreach (Panel p in flowLayoutPanel1.Controls)
            {
                foreach (Control c in p.Controls)
                {
                    if (c is RadioButton rb)
                    {
                        rb.Checked = false;
                    }
                }
            }
            selectConflict = null;
            button3.Enabled = false;
            tabControl1.SelectedTab = tabPage1;
        }
    }
}
