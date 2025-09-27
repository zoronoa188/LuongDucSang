using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace _2312735_LuongDucSang
{
    internal class DocGhiCacFile
    {
        private static string txtPath = "students.txt";

        // Ghi ra file TXT
        public static void SaveToTxt(List<Student> ds)
        {
            var lines = ds.Select(sv => sv.ToDataLine()).ToList();
            File.WriteAllLines(txtPath, lines);
        }

        // Đọc từ file TXT
        public static List<Student> LoadFromTxt()
        {
            var ds = new List<Student>();

            if (!File.Exists(txtPath))
                return ds;

            foreach (var line in File.ReadAllLines(txtPath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var sv = Student.Parse(line);
                if (sv != null) ds.Add(sv);
            }

            return ds;
        }
    }
}