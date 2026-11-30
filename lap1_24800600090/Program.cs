using System;

class Program
{
    static void Main(string[] args)
    {
        Random rd = new Random();
        int soMay = rd.Next(100, 1000);
        string soBiMat = soMay.ToString();

        string soDoan;
        string ketQua;
        int lan = 0;
        bool win = false;

        Console.WriteLine("=== CHUONG TRINH DOAN SO ===");

        while (lan < 7)
        {
            Console.Write("Lan doan thu " + (lan + 1) + ": ");
            soDoan = Console.ReadLine();

            if (soDoan.Length != 3)
            {
                Console.WriteLine("Vui long nhap so co 3 chu so!");
                continue;
            }

            ketQua = "";

            for (int i = 0; i < 3; i++)
            {
                if (soDoan[i] == soBiMat[i])
                {
                    ketQua = ketQua + "+";
                }
                else if (soBiMat.Contains(soDoan[i]))
                {
                    ketQua = ketQua + "?";
                }
                else
                {
                    ketQua = ketQua + " ";
                }
            }

            lan++;

            Console.WriteLine("Nguoi choi doan: " + soDoan);
            Console.WriteLine("Ket qua phan hoi: " + ketQua);

            if (soDoan == soBiMat)
            {
                win = true;
                break;
            }
        }

        if (win == true)
        {
            Console.WriteLine("Chuc mung! Ban da chien thang!");
        }
        else
        {
            Console.WriteLine("Ban da thua!");
            Console.WriteLine("So may tinh da tao la: " + soBiMat);
        }
    }
}