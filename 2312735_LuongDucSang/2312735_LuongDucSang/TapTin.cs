using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace _2312735_LuongDucSang
{
    public static class TapTin

    {
        private static string filePath = Path.Combine(
             Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
             "sinhvien.json");  // lưu dạng JSON

        // Ghi danh sách ra file (JSON)
        public static void GhiDanhSach(List<Student> danhSach)
        {
            string json = JsonConvert.SerializeObject(danhSach, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        // Đọc danh sách từ file (JSON)
        public static List<Student> DocDanhSach()
        {
            if (!File.Exists(filePath))
                return new List<Student>();

            string duLieu = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<Student>>(duLieu) ?? new List<Student>();
        }
    }
}