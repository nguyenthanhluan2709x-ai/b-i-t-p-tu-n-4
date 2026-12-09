using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace baitaptuan4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();

            if (form.ShowDialog() == DialogResult.OK)
            {
                ListViewItem dong = new ListViewItem(form.MaNV);
                dong.SubItems.Add(form.TenNV);
                dong.SubItems.Add(form.Luong);

                lvw_Contacts.Items.Add(dong);
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (lvw_Contacts.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa.");
                return;
            }

            ListViewItem dong = lvw_Contacts.SelectedItems[0];

            Form2 form = new Form2(
                dong.Text,
                dong.SubItems[1].Text,
                dong.SubItems[2].Text);

            if (form.ShowDialog() == DialogResult.OK)
            {
                dong.Text = form.MaNV;
                dong.SubItems[1].Text = form.TenNV;
                dong.SubItems[2].Text = form.Luong;
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (lvw_Contacts.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.");
                return;
            }

            lvw_Contacts.Items.Remove(lvw_Contacts.SelectedItems[0]);
        }

        private void btn_Dong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
