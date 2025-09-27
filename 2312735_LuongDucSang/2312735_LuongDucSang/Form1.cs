using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _2312735_LuongDucSang
{
    public partial class Form1 : Form
    {
        private QuanLySinhVien manager = new QuanLySinhVien();

        public Form1()
        {
            InitializeComponent();
            HienThiDanhSach(manager.GetAll());
            KhoiTaoContextMenu();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
        }
        private void HienThiDanhSach(List<Student> ds)
        {
            lvDanhSachSinhVien.Items.Clear();
            foreach (var sv in ds.OrderBy(s => s.MSSV))
            {
                var item = new ListViewItem(sv.MSSV);
                item.SubItems.Add(sv.HoVaTenLot);
                item.SubItems.Add(sv.Ten);
                item.SubItems.Add(sv.NgaySinh.ToString("dd/MM/yyyy"));
                //item.SubItems.Add(sv.GioiTinh);
                item.SubItems.Add(sv.Lop);
                item.SubItems.Add(sv.SoCMND);
                item.SubItems.Add(sv.SoDT);
                item.SubItems.Add(sv.DiaChi);
                item.SubItems.Add(string.Join(",", sv.MonDangKy));
                item.Tag = sv; // lưu đối tượng Student
                lvDanhSachSinhVien.Items.Add(item);
            }
        }
        private Student LayThongTinTuForm()
        {
            var sv = new Student
            {
                MSSV = txtMSSV.Text.Trim(),
                HoVaTenLot = txtHoTenLot.Text.Trim(),
                Ten = txtTen.Text.Trim(),
                Lop = cboLop.Text.Trim(),
                SoCMND = mtxtCMND.Text.Trim(),
                SoDT = txtSoDT.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                MonDangKy = cblMonHoc.CheckedItems.Cast<string>().ToList()
            };
            return sv;
        }
        

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            var sv = LayThongTinTuForm();
            if (!manager.Add(sv, out string error))
            {
                MessageBox.Show(error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            HienThiDanhSach(manager.GetAll());
            MessageBox.Show("Đã thêm sinh viên thành công!");
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            Student sv = LayThongTinTuForm();
            string error = "";

            if (!manager.Update(sv, out error))
            {
                MessageBox.Show(error, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HienThiDanhSach(manager.GetAll());
            MessageBox.Show("Đã cập nhật thông tin sinh viên thành công!");
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            frmTimKiem frm = new frmTimKiem(this); // truyền Form1 vào frmTimKiem
            frm.ShowDialog();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?",
                                        "Xác nhận",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void lvDanhSachSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDanhSachSinhVien.SelectedItems.Count == 0) return;

            var sv = (Student)lvDanhSachSinhVien.SelectedItems[0].Tag;
            txtMSSV.Text = sv.MSSV;
            txtHoTenLot.Text = sv.HoVaTenLot;
            txtTen.Text = sv.Ten;
            cboLop.Text = sv.Lop;
            mtxtCMND.Text = sv.SoCMND;
            txtSoDT.Text = sv.SoDT;
            txtDiaChi.Text = sv.DiaChi;

            // reset môn học
            for (int i = 0; i < cblMonHoc.Items.Count; i++)
                cblMonHoc.SetItemChecked(i, sv.MonDangKy.Contains(cblMonHoc.Items[i].ToString()));
        }
        public void TimKiem(string tuKhoa, string kieuTim)
        {
            List<Student> ketQua = new List<Student>();

            if (kieuTim == "MSSV")
            {
                ketQua = manager.GetAll()
                                .Where(sv => sv.MSSV.Contains(tuKhoa))
                                .ToList();
            }
            else if (kieuTim == "Ten")
            {
                ketQua = manager.GetAll()
                                .Where(sv => sv.Ten.Contains(tuKhoa))
                                .ToList();
            }
            else if (kieuTim == "Lop")
            {
                ketQua = manager.GetAll()
                                .Where(sv => sv.Lop.Contains(tuKhoa))
                                .ToList();
            }

            // Nếu không tìm thấy
            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy sinh viên nào!");
                return;
            }

            // Hiển thị kết quả trên lvDanhSach
            HienThiDanhSach(ketQua);
        }
        private void XoaSinhVienDaChon(object sender, EventArgs e)
        {
            if (lvDanhSachSinhVien.CheckedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn ít nhất 1 sinh viên để xóa!");
                return;
            }

            var listMssv = lvDanhSachSinhVien.CheckedItems.Cast<ListViewItem>()
                               .Select(i => ((Student)i.Tag).MSSV)
                               .ToList();

            manager.Delete(listMssv);
            HienThiDanhSach(manager.GetAll());
        }
        private void ThemMonHoc(object sender, EventArgs e)
        {
        }
        private void XoaMonHoc(object sender, EventArgs e)
        {
            if (cblMonHoc.SelectedIndex >= 0)
                cblMonHoc.Items.RemoveAt(cblMonHoc.SelectedIndex);
        }

        private void btnTXT_Click(object sender, EventArgs e)
        {
            var ds = DocGhiCacFile.LoadFromTxt();

            lvDanhSachSinhVien.Items.Clear();

            foreach (var sv in ds)
            {
                var item = new ListViewItem(sv.MSSV);
                item.SubItems.Add(sv.HoVaTenLot);
                item.SubItems.Add(sv.Ten);
                item.SubItems.Add(sv.NgaySinh.ToString("dd/MM/yyyy"));
                item.SubItems.Add(sv.GioiTinh);
                item.SubItems.Add(sv.Lop);
                item.SubItems.Add(sv.SoCMND);
                item.SubItems.Add(sv.SoDT);
                item.SubItems.Add(sv.DiaChi);
                item.SubItems.Add(string.Join(",", sv.MonDangKy));

                lvDanhSachSinhVien.Items.Add(item);
            }
        }
        private void mnuXoa_Click(object sender, EventArgs e)
        {
            // Ví dụ: Xoá sinh viên đang chọn trong ListView
            if (lvDanhSachSinhVien.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in lvDanhSachSinhVien.SelectedItems)
                {
                    lvDanhSachSinhVien.Items.Remove(item);
                }
                MessageBox.Show("Đã xoá sinh viên được chọn.");
            }
            else
            {
                MessageBox.Show("Hãy chọn ít nhất một sinh viên để xoá.");
            }
        }
        // ContextMenu cho môn học & danh sách
        private void KhoiTaoContextMenu()
        {
            // context menu danh sách sinh viên
            ContextMenuStrip cms = new ContextMenuStrip();
            cms.Items.Add("Xóa", null, mnuXoa_Click);
            lvDanhSachSinhVien.ContextMenuStrip = cms;

            // context menu môn học (thêm / xóa thủ công)
            ContextMenuStrip cmsMon = new ContextMenuStrip();
            cmsMon.Items.Add("Thêm môn mới", null, (s, e) =>
            {
                string mon = Microsoft.VisualBasic.Interaction.InputBox("Nhập tên môn:", "Thêm môn");
                if (!string.IsNullOrWhiteSpace(mon))
                    cblMonHoc.Items.Add(mon, true);
            });
            cmsMon.Items.Add("Xóa môn được chọn", null, (s, e) =>
            {
                for (int i = cblMonHoc.CheckedItems.Count - 1; i >= 0; i--)
                    cblMonHoc.Items.Remove(cblMonHoc.CheckedItems[i]);
            });
            cblMonHoc.ContextMenuStrip = cmsMon;
        }
    }
 }
 
 


