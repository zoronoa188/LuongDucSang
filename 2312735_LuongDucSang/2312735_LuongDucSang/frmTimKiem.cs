using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2312735_LuongDucSang
{
    public partial class frmTimKiem : Form
    {
        private Form1 ownerForm;
        public frmTimKiem(Form1 form)
        {
            InitializeComponent();
            ownerForm = form;
        }

        private void frmTimKiem_Load(object sender, EventArgs e)
        {

        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Nhập từ khóa tìm kiếm!");
                return;
            }

            string kieuTim = "MSSV";
            if (rdnTen.Checked) kieuTim = "Ten";
            else if (rdnLop.Checked) kieuTim = "Lop";

            // Gọi phương thức tìm kiếm trong Form1
            ownerForm.TimKiem(tuKhoa, kieuTim);

            this.Close(); // tắt form tìm kiếm
        }
    }
}
