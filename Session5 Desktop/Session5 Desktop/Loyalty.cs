using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Session5_Desktop.models;
using System;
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
    public partial class Loyalty : Form
    {
        public static List<LoyaltyCustomer> list = new List<LoyaltyCustomer>();
        public static List<Customer> customers = new List<Customer>();
        public static List<Promotion> promotions = new List<Promotion>();
        int cusId;
        string member;
        public Loyalty()
        {
            InitializeComponent();
            _ = loadtable();
        }

        public async Task loadtable()
        {
            list = await helper.get<List<LoyaltyCustomer>>("loyalCustomer");
            getdata();
            int totalCount = (list.Count + 19) / 20;
            label2.Text = $"Page {index + 1} of {totalCount}";
        }

        public void getdata()
        {
            var key = textBox1.Text.ToLower().Trim();
            var filter = list.Where(x =>
                x.CustomerId.ToString().Contains(key) || x.FirstName.ToLower().Contains(key)
                || x.Email.ToLower().Contains(key)).Take(20).ToList();

            dataGridView1.DataSource = filter;
        }

        bool isAscending = true;

        private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var sort = dataGridView1.Columns[e.ColumnIndex].DataPropertyName;

            isAscending = !isAscending;

            if (isAscending)
            {
                list = list.OrderBy(x => x.GetType().GetProperty(sort).GetValue(x)).ToList();
            }
            else
            {
                list = list.OrderByDescending(x => x.GetType().GetProperty(sort).GetValue(x)).ToList();
            }
            getdata();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            getdata();
        }

        int index = 0;
        int data = 20;

        private void button2_Click(object sender, EventArgs e)
        {
            int totalCount = (list.Count + 19) / 20;
            if ((index + 1) * data < list.Count)
            {
                index++;
                var temp = list.Skip(index * data).Take(data).ToList();
                dataGridView1.DataSource = temp;
            }
            label2.Text = $"Page {index + 1} of {totalCount}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int totalCount = (list.Count + 19) / 20;
            if (index > 0)
            {
                index--;
                var temp = list.Skip(index * data).Take(data).ToList();
                dataGridView1.DataSource = temp;
            }
            label2.Text = $"Page {index + 1} of {totalCount}";
        }

        private async void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var data = dataGridView1.Rows[e.RowIndex].DataBoundItem as LoyaltyCustomer;

            panel1.Visible = true;
            panel2.Visible = false;

            if (data.Points >= 1000)
            {
                button6.Visible = true;
            }
            else
            {
                button6.Visible = false;
            }
            cusId = data.CustomerId;
            member = data.MembershipStatus;
            label10.Text = data.CustomerId.ToString();
            label14.Text = data.FirstName;
            label13.Text = data.LastName;
            label12.Text = data.Email;
            label11.Text = data.MembershipStatus;
            numericUpDown1.Value = data.Points;

            var list2 = await helper.get<List<Order>>("orders");
            var data2 = list2.Where(x => x.CustomerId == data.CustomerId).ToList();
            dataGridView2.DataSource = data2;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
        }

        private void dataGridView2_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //if (e.RowIndex < 0) return;

            //var data = dataGridView2.Rows[e.RowIndex].DataBoundItem as Order;
            //if (e.ColumnIndex == 2)
            //{
            //    var custom = customers.FirstOrDefault(x => x.CustomerId == data.CustomerId);

            //    int point = 0;
            //    if (custom != null)
            //    {
            //        if (custom.MembershipStatus == "Basic")
            //        {
            //            point = 10;
            //        }
            //        else if (custom.MembershipStatus == "Silver")
            //        {
            //            point = 12;
            //        }
            //        else if (custom.MembershipStatus == "Gold")
            //        {
            //            point = 15;
            //        }
            //    }
            //    e.Value = point;
            //}

            //    if (e.ColumnIndex == 3)
            //    {
            //        int bonus = 0;

            //        var custom = customers.FirstOrDefault(x => x.CustomerId == data.CustomerId);

            //        if (custom != null && custom.JoinDate.HasValue)
            //        {
            //            if (custom.JoinDate.Value.Month == DateTime.Today.Month &&
            //            custom.JoinDate.Value.Day == DateTime.Today.Day)
            //            {
            //                bonus += 25;
            //            }
            //        }

            //        var promo = promotions.FirstOrDefault(x => x.PromotionId == data.PromotionId);

            //        if (promo != null)
            //        {
            //            var start = promo.StartDate.ToDateTime(TimeOnly.MinValue);
            //            var end = promo.EndDate.ToDateTime(TimeOnly.MinValue);

            //            if (data.OrderDate.Date >= start.Date && data.OrderDate.Date <= end.Date)
            //            {
            //                bonus += 5;
            //            }
            //        }
            //        e.Value = bonus;
            //        e.FormattingApplied = true;
            //    }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            var data = new LoyaltyProgram
            {
                CustomerId = cusId,
                Points = (int)numericUpDown1.Value,
                MembershipTier = label11.Text
            };

            var save = await helper.put<LoyaltyProgram>("editLoyal", data);

            if (save != null)
            {
                MessageBox.Show("Update successfully", "Success", MessageBoxButtons.OK);
                loadtable();
                return;
            }
            MessageBox.Show("Unsuccessful", "Error", MessageBoxButtons.OK);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            panel3.Visible = true;

            if (member == "Basic" || member == "Silver")
            {
                button10.Visible = true;
                return;
            }
            button10.Visible = false;
        }

        private async void button10_Click(object sender, EventArgs e)
        {
            if (label11.Text == "Basic")
            {
                label11.Text = "Silver";
                numericUpDown1.Value = numericUpDown1.Value - 1000;
            }
            else if (label11.Text == "Silver")
            {
                label11.Text = "Gold";
                numericUpDown1.Value = numericUpDown1.Value - 1000;
            }

            var data = new LoyaltyProgram
            {
                CustomerId = cusId,
                Points = (int)numericUpDown1.Value,
                MembershipTier = label11.Text
            };

            var save = await helper.put<LoyaltyProgram>("editLoyal", data);

            if (save != null)
            {
                MessageBox.Show("Update successfully", "Success", MessageBoxButtons.OK);
                panel3.Visible = false;
                loadtable();
                return;
            }
            MessageBox.Show("Unsuccessful", "Error", MessageBoxButtons.OK);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
        }
    }
}
