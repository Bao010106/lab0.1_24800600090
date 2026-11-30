int tong, max, a, b, c;
float tb;

Console.Write("Nhap a : ");
a = int.Parse(Console.ReadLine());

Console.Write("Nhap b : ");
b = int.Parse(Console.ReadLine());

Console.Write("nhap c : ");
c = int.Parse(Console.ReadLine());

tong = a + b + c;
tb = (float)tong / 3;

Console.WriteLine("Tong 3 so la : " + tong);
Console.WriteLine("Trung binh cong lai: " + tb);

max = a;

if (b > max)
{
    max = b;
}

if (c > max)
{
    max = c;
}
Console.WriteLine("so lon nhat la: " + max);
