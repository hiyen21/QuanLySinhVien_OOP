using System;
using System.Collections.Generic;

namespace OOP_B1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<SinhVien> danhSachSV = new List<SinhVien>();

            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine());

            // Nhập danh sách sinh viên
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhập sinh viên thứ {i + 1} ---");
                SinhVien sv = new SinhVien();
                sv.Nhap();
                danhSachSV.Add(sv);
            }

            // Hiển thị danh sách sinh viên
            Console.WriteLine("\n===== DANH SÁCH SINH VIÊN =====");
            foreach (SinhVien sv in danhSachSV)
            {
                sv.HienThi();
                sv.DiHoc();
                sv.LamBaiThi();
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
