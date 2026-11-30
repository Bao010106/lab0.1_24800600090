using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab01_03
{
    // Lop co so
    class Person
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }

        public Person(string maSo, string hoTen, string khoa)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }

        public override string ToString()
        {
            return "MaSo: " + MaSo + " | Ho ten: " + HoTen + " | Khoa: " + Khoa;
        }
    }

    class Student : Person
    {
        public double DiemTB { get; set; }
        public string? SoDienThoai { get; set; }   // cho phep de trong

        public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
            : base(maSo, hoTen, khoa)
        {
            DiemTB = diemTB;
            SoDienThoai = soDienThoai;
        }

        public override string ToString()
        {
            string sdt = string.IsNullOrWhiteSpace(SoDienThoai) ? "(chua co)" : SoDienThoai;
            return base.ToString() + " | DiemTB: " + DiemTB + " | SDT: " + sdt;
        }
    }

    class Teacher : Person
    {
        public string ChuyenMon { get; set; }

        public Teacher(string maSo, string hoTen, string khoa, string chuyenMon)
            : base(maSo, hoTen, khoa)
        {
            ChuyenMon = chuyenMon;
        }

        public override string ToString()
        {
            return base.ToString() + " | Chuyen mon: " + ChuyenMon;
        }
    }

    class Program
    {
        // danh sach chung cho ca sinh vien va giang vien
        static List<Person> danhSach = new List<Person>();

        static void Main(string[] args)
        {
            int chon;
            do
            {
                Console.WriteLine();
                Console.WriteLine("===== QUAN LY SINH VIEN VA GIANG VIEN =====");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Them giao vien");
                Console.WriteLine("3. Xuat danh sach sinh vien");
                Console.WriteLine("4. Xuat danh sach giao vien");
                Console.WriteLine("5. So luong tung danh sach (tong so sinh vien, tong so giao vien)");
                Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
                Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua \"Lap trinh\"");
                Console.WriteLine("8. Xuat sinh vien co diem trung binh cao nhat va thuoc khoa \"CNTT\"");
                Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    chon = -1; // nhap chu thi coi nhu chon sai
                }

                switch (chon)
                {
                    case 1: ThemSinhVien(); break;
                    case 2: ThemGiaoVien(); break;
                    case 3: XuatDanhSachSV(); break;
                    case 4: XuatDanhSachGV(); break;
                    case 5: DemSoLuong(); break;
                    case 6: XuatSVKhoaCNTT(); break;
                    case 7: XuatGVLapTrinh(); break;
                    case 8: SVDiemCaoNhatCNTT(); break;
                    case 9: ThongKeXepLoai(); break;
                    case 0: Console.WriteLine("Tam biet!"); break;
                    default: Console.WriteLine("=> Chuc nang khong hop le, chon lai."); break;
                }
            } while (chon != 0);
        }

        // ---------- Ham ho tro ----------

        // Lay danh sach sinh vien trong danhSach chung
        static List<Student> LayDanhSachSV()
        {
            return danhSach.OfType<Student>().ToList();
        }

        // Lay danh sach giang vien
        static List<Teacher> LayDanhSachGV()
        {
            return danhSach.OfType<Teacher>().ToList();
        }

        // Kiem tra trung MaSo
        static bool TrungMaSo(string maSo)
        {
            return danhSach.Any(x => x.MaSo == maSo);
        }

        // Nhap chuoi khong duoc de trong
        static string NhapChuoi(string thongBao)
        {
            while (true)
            {
                Console.Write(thongBao);
                string s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s))
                    return s.Trim();
                Console.WriteLine("=> Khong duoc de trong, nhap lai.");
            }
        }

        // Nhap so thuc trong khoang min - max
        static double NhapSo(string thongBao, double min, double max)
        {
            double gtri;
            while (true)
            {
                Console.Write(thongBao);
                if (double.TryParse(Console.ReadLine(), out gtri) && gtri >= min && gtri <= max)
                    return gtri;
                Console.WriteLine("=> Gia tri khong hop le, nhap lai (tu " + min + " den " + max + ").");
            }
        }

        // Xep loai theo diem trung binh
        static string XepLoai(double diemTB)
        {
            if (diemTB >= 9.0) return "Xuat sac";
            if (diemTB >= 8.0) return "Gioi";
            if (diemTB >= 6.5) return "Kha";
            if (diemTB >= 5.0) return "Trung binh";
            return "Yeu";
        }

        // ---------- Cac chuc nang ----------

        static void ThemSinhVien()
        {
            Console.WriteLine("--- Them sinh vien ---");

            string maSo;
            while (true)
            {
                maSo = NhapChuoi("Nhap ma so: ");
                if (TrungMaSo(maSo))
                    Console.WriteLine("=> Ma so da ton tai, nhap lai.");
                else
                    break;
            }

            string hoTen = NhapChuoi("Nhap ho ten: ");
            string khoa = NhapChuoi("Nhap khoa: ");
            double diemTB = NhapSo("Nhap diem trung binh (0 - 10): ", 0.0, 10.0);

            Console.Write("Nhap so dien thoai (de trong neu khong co): ");
            string? sdt = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(sdt))
                sdt = null;

            Student sv = new Student(maSo, hoTen, khoa, diemTB, sdt);
            danhSach.Add(sv);
            Console.WriteLine("=> Them sinh vien thanh cong!");
        }

        static void ThemGiaoVien()
        {
            Console.WriteLine("--- Them giao vien ---");

            string maSo;
            while (true)
            {
                maSo = NhapChuoi("Nhap ma so: ");
                if (TrungMaSo(maSo))
                    Console.WriteLine("=> Ma so da ton tai, nhap lai.");
                else
                    break;
            }

            string hoTen = NhapChuoi("Nhap ho ten: ");
            string khoa = NhapChuoi("Nhap khoa: ");
            string chuyenMon = NhapChuoi("Nhap chuyen mon: ");

            Teacher gv = new Teacher(maSo, hoTen, khoa, chuyenMon);
            danhSach.Add(gv);
            Console.WriteLine("=> Them giao vien thanh cong!");
        }

        static void XuatDanhSachSV()
        {
            Console.WriteLine("--- Danh sach sinh vien ---");
            List<Student> danhSachSV = LayDanhSachSV();
            if (danhSachSV.Count == 0)
            {
                Console.WriteLine("Chua co sinh vien nao.");
                return;
            }
            foreach (Student sv in danhSachSV)
            {
                Console.WriteLine(sv.ToString());
            }
        }

        static void XuatDanhSachGV()
        {
            Console.WriteLine("--- Danh sach giao vien ---");
            List<Teacher> danhSachGV = LayDanhSachGV();
            if (danhSachGV.Count == 0)
            {
                Console.WriteLine("Chua co giao vien nao.");
                return;
            }
            foreach (Teacher gv in danhSachGV)
            {
                Console.WriteLine(gv.ToString());
            }
        }

        static void DemSoLuong()
        {
            Console.WriteLine("Tong so sinh vien: " + LayDanhSachSV().Count());
            Console.WriteLine("Tong so giao vien: " + LayDanhSachGV().Count());
        }

        static void XuatSVKhoaCNTT()
        {
            Console.WriteLine("--- Sinh vien khoa CNTT ---");
            var ketQua = LayDanhSachSV().Where(x => x.Khoa == "CNTT").ToList();
            if (ketQua.Count == 0)
            {
                Console.WriteLine("Khong co sinh vien nao thuoc khoa CNTT.");
                return;
            }
            foreach (Student sv in ketQua)
            {
                Console.WriteLine(sv);
            }
        }

        static void XuatGVLapTrinh()
        {
            Console.WriteLine("--- Giao vien co chuyen mon chua \"Lap trinh\" ---");
            var ketQua = LayDanhSachGV()
                            .Where(x => x.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase))
                            .ToList();
            if (ketQua.Count == 0)
            {
                Console.WriteLine("Khong tim thay giao vien phu hop.");
                return;
            }
            foreach (Teacher gv in ketQua)
            {
                Console.WriteLine(gv);
            }
        }

        static void SVDiemCaoNhatCNTT()
        {
            Console.WriteLine("--- Sinh vien diem TB cao nhat khoa CNTT ---");
            var dsCNTT = LayDanhSachSV().Where(x => x.Khoa == "CNTT").ToList();

            // phai kiem tra rong truoc, neu khong First() se bi loi
            if (dsCNTT.Count == 0)
            {
                Console.WriteLine("Khong co sinh vien nao thuoc khoa CNTT.");
                return;
            }

            Student svMax = dsCNTT.OrderByDescending(x => x.DiemTB).First();
            Console.WriteLine(svMax);
        }

        static void ThongKeXepLoai()
        {
            Console.WriteLine("--- Thong ke theo xep loai ---");
            var danhSachSV = LayDanhSachSV();
            if (danhSachSV.Count == 0)
            {
                Console.WriteLine("Chua co sinh vien nao.");
                return;
            }

            var nhom = danhSachSV.GroupBy(x => XepLoai(x.DiemTB));
            foreach (var n in nhom)
            {
                Console.WriteLine(n.Key + ": " + n.Count() + " sinh vien");
            }
        }
    }
}