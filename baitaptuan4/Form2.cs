using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitaptuan4
{
    public partial class Form2 : Form
    {
        public string MaNV { get; private set; }
        public string TenNV { get; private set; }
        public string Luong { get; private set; }

        public Form2()
        {
            InitializeComponent();
        }

        // Dùng khi sửa: mở Form2 với dữ liệu đang có
        public Form2(string maNV, string ten, string luong) : this()
        {
            txt_MSNV.Text = maNV;
            txt_Ten.Text = ten;
            txt_Luong.Text = luong;
        }
        private void btn_DongY_Click_1(object sender, EventArgs e)
        {
            if (txt_MSNV.Text == "" ||
                txt_Ten.Text == "" ||
                txt_Luong.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            MaNV = txt_MSNV.Text;
            TenNV = txt_Ten.Text;
            Luong = txt_Luong.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btn_BoQua_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }



}
