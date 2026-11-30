using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string MaSo;
    public string HoTen;
    public string Khoa;
    public double DiemTB;
    public string SoDienThoai;

    public Student(string maSo, string hoTen, string khoa, double diemTB, string sdt)
    {
        MaSo = maSo;
        HoTen = hoTen;
        Khoa = khoa;
        DiemTB = diemTB;
        SoDienThoai = sdt;
    }

    public override string ToString()
    {
        return MaSo + " - " + HoTen + " - " + Khoa +
               " - " + DiemTB + " - " + SoDienThoai;
    }
}

class Program
{
    static List<Student> danhSach = new List<Student>();

    static void Main(string[] args)
    {
        int chon;

        do
        {
            Console.WriteLine("\n===== QUAN LY SINH VIEN =====");
            Console.WriteLine("1. Them sinh vien");
            Console.WriteLine("2. Xuat danh sach sinh vien");
            Console.WriteLine("3. Tim kiem theo ho ten");
            Console.WriteLine("4. Loc theo khoa");
            Console.WriteLine("5. Sap xep theo diem trung binh");
            Console.WriteLine("6. Thong ke theo khoa");
            Console.WriteLine("0. Thoat");

            Console.Write("Nhap lua chon: ");
            chon = int.Parse(Console.ReadLine());

            switch (chon)
            {
                case 1:
                    ThemSinhVien();
                    break;

                case 2:
                    XuatDanhSach(danhSach);
                    break;

                case 3:
                    TimKiem();
                    break;

                case 4:
                    LocTheoKhoa();
                    break;

                case 5:
                    SapXep();
                    break;

                case 6:
                    ThongKe();
                    break;

                case 0:
                    Console.WriteLine("Thoat chuong trinh!");
                    break;

                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }

        } while (chon != 0);
    }

    static void ThemSinhVien()
    {
        Console.Write("Nhap ma so: ");
        string ma = Console.ReadLine();

        Console.Write("Nhap ho ten: ");
        string ten = Console.ReadLine();

        Console.Write("Nhap khoa: ");
        string khoa = Console.ReadLine();

        Console.Write("Nhap diem trung binh: ");
        double diem = double.Parse(Console.ReadLine());

        Console.Write("Nhap so dien thoai: ");
        string sdt = Console.ReadLine();

        if (sdt == "")
        {
            sdt = "Chua cap nhat";
        }

        Student sv = new Student(ma, ten, khoa, diem, sdt);

        danhSach.Add(sv);

        Console.WriteLine("Them sinh vien thanh cong!");
    }

    static void XuatDanhSach(IEnumerable<Student> ds)
    {
        Console.WriteLine("\n--- DANH SACH SINH VIEN ---");

        if (!ds.Any())
        {
            Console.WriteLine("Danh sach rong!");
        }
        else
        {
            foreach (Student sv in ds)
            {
                Console.WriteLine(sv);
            }
        }
    }

    static void TimKiem()
    {
        Console.Write("Nhap ho ten can tim: ");
        string ten = Console.ReadLine();

        var ketQua = danhSach.Where(s =>
            s.HoTen.ToLower().Contains(ten.ToLower()));

        XuatDanhSach(ketQua);
    }

    static void LocTheoKhoa()
    {
        Console.Write("Nhap ten khoa: ");
        string khoa = Console.ReadLine();

        var ketQua = danhSach.Where(s =>
            s.Khoa.ToLower() == khoa.ToLower());

        XuatDanhSach(ketQua);
    }

    static void SapXep()
    {
        var ketQua = danhSach.OrderByDescending(s => s.DiemTB);

        Console.WriteLine("\n--- DANH SACH SAU KHI SAP XEP ---");
        XuatDanhSach(ketQua);
    }

    static void ThongKe()
    {
        Console.WriteLine("\n--- THONG KE THEO KHOA ---");

        var ketQua = danhSach.GroupBy(s => s.Khoa);

        foreach (var nhom in ketQua)
        {
            Console.WriteLine("Khoa: " + nhom.Key);
            Console.WriteLine("So luong sinh vien: " + nhom.Count());
            Console.WriteLine("Diem trung binh: " +
                nhom.Average(s => s.DiemTB).ToString("0.00"));
            Console.WriteLine("----------------------");
        }
    }
}