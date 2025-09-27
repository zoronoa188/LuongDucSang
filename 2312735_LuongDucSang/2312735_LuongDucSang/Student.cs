using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312735_LuongDucSang
{
    public class Student
    {
            public string MSSV { get; set; }
            public string HoVaTenLot { get; set; }
            public string Ten { get; set; }
            public DateTime NgaySinh { get; set; }
            public string Lop { get; set; }
            public string SoCMND { get; set; }
            public string SoDT { get; set; }
            public string DiaChi { get; set; }
            public string GioiTinh { get; set; }
            public List<string> MonDangKy { get; set; }

            public Student()
            {
                MonDangKy = new List<string>();
            }
    public Student(string mssv, string hoVaTenLot, string ten, DateTime ngaySinh,
                   string lop, string cmnd, string soDT, string diaChi,
                   string gioiTinh, List<string> monDangKy)
        {
            MSSV = mssv;
            HoVaTenLot = hoVaTenLot;
            Ten = ten;
            NgaySinh = ngaySinh;
            Lop = lop;
            SoCMND = cmnd;
            SoDT = soDT;
            DiaChi = diaChi;
            GioiTinh = gioiTinh;
            MonDangKy = monDangKy ?? new List<string>();
        }

        // Chuẩn hóa thành 1 dòng để ghi file
    public string ToDataLine()
        {
            return $"{MSSV};{HoVaTenLot};{Ten};{NgaySinh:dd/MM/yyyy};{Lop};{SoCMND};{SoDT};{DiaChi};{GioiTinh};{string.Join(",", MonDangKy)}";
        }

        // Đọc từ 1 dòng trong file txt
    public static Student Parse(string line)
        {
            var parts = line.Split(';');
            if (parts.Length < 8) return null;

            return new Student
            {
                MSSV = parts[0].Trim(),
                HoVaTenLot = parts[1].Trim(),
                Ten = parts[2].Trim(),
                NgaySinh = DateTime.TryParse(parts[3], out DateTime dt) ? dt : DateTime.MinValue,
                Lop = parts[4].Trim(),
                SoCMND = parts[5].Trim(),
                SoDT = parts[6].Trim(),
                DiaChi = parts[7].Trim()
            };
        }

        // Kiểm tra dữ liệu hợp lệ theo đề
        public bool IsValid(out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(MSSV) || MSSV.Length != 7)
            {
                error = "MSSV phải gồm 7 chữ số.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(SoCMND) || SoCMND.Length != 9)
            {
                error = "Số CMND phải gồm 9 chữ số.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(SoDT) || SoDT.Length != 10)
            {
                error = "Số điện thoại phải gồm 10 chữ số.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Ten))
            {
                error = "Tên không được để trống.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Lop))
            {
                error = "Lớp không được để trống.";
                return false;
            }

            return true; // Hợp lệ
        }

        public override string ToString()
        {
            return $"{MSSV} - {HoVaTenLot} {Ten}";
        }
    }
}
