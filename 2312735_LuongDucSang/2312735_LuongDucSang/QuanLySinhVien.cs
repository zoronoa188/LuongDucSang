using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312735_LuongDucSang
{
    public class QuanLySinhVien
    {


        private List<Student> ds = new List<Student>();

        public QuanLySinhVien()
        {
            ds = DocGhiCacFile.LoadFromTxt();
        }

        public List<Student> GetAll() => ds;

        public bool Add(Student sv, out string error)
        {
            if (!sv.IsValid(out error))
            {
                return false;
            }
            if (ds.Any(x => x.MSSV == sv.MSSV))
            {
                error = "MSSV đã tồn tại";
                return false;
            }
            ds.Add(sv);
            DocGhiCacFile.SaveToTxt(ds);
            return true;
        }

        public bool Update(Student sv, out string error)
        {
            if (!sv.IsValid(out error)) return false;

            var existing = ds.FirstOrDefault(x => x.MSSV == sv.MSSV);
            if (existing == null)
            {
                error = "Không tìm thấy sinh viên để cập nhật";
                return false;
            }

            // Cập nhật trực tiếp các thuộc tính
            existing.HoVaTenLot = sv.HoVaTenLot;
            existing.Ten = sv.Ten;
            existing.NgaySinh = sv.NgaySinh;
            existing.GioiTinh = sv.GioiTinh;
            existing.Lop = sv.Lop;
            existing.SoCMND = sv.SoCMND;
            existing.SoDT = sv.SoDT;
            existing.DiaChi = sv.DiaChi;
            existing.MonDangKy = sv.MonDangKy;

            DocGhiCacFile.SaveToTxt(ds); // ghi toàn bộ danh sách xuống file
            return true;
        }

        public void Delete(List<string> mssvs)
        {
            ds.RemoveAll(s => mssvs.Contains(s.MSSV));
            DocGhiCacFile.SaveToTxt(ds);
        }

        public List<Student> Search(string keyword, string type)
        {
            keyword = keyword.ToLower();
            if (type == "MSSV")
                return ds.Where(s => s.MSSV.Contains(keyword)).ToList();
            else if (type == "Tên")
                return ds.Where(s => s.Ten.ToLower().Contains(keyword)).ToList();
            else if (type == "Lớp")
                return ds.Where(s => s.Lop.ToLower().Contains(keyword)).ToList();
            return new List<Student>();
        }
    }
}