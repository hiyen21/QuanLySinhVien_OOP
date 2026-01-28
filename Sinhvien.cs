using System;

namespace OOP_B1
{
    class SinhVien
    {
        // Thuộc tính
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public int Tuoi { get; set; }

        // Phương thức nhập
        public void Nhap()
        {
            Console.Write("Nhập mã sinh viên: ");
            MaSV = Console.ReadLine();

            Console.Write("Nhập họ tên: ");
            HoTen = Console.ReadLine();

            Console.Write("Nhập tuổi: ");
            Tuoi = int.Parse(Console.ReadLine());
        }

        // Phương thức hiển thị
        public void HienThi()
        {
            Console.WriteLine($"Mã SV: {MaSV} | Họ tên: {HoTen} | Tuổi: {Tuoi}");
        }

        // Hành vi
        public void DiHoc()
        {
            Console.WriteLine($"{HoTen} đang đi học.");
        }

        public void LamBaiThi()
        {
            Console.WriteLine($"{HoTen} đang làm bài thi.");
        }
    }
}
