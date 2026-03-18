using System;
using System.Collections.Generic;

class Bai15
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Ho va ten: Pham Thanh Tien \nMsv: 2415053122341");
        Console.WriteLine("Bai 15: Tu dien Anh - Viet (Dictionary)");
        Dictionary<string, string> tuDien = new Dictionary<string, string>();
        tuDien.Add("Hello", "Xin chao");
        tuDien.Add("Student", "Sinh vien");
        tuDien.Add("Teacher", "Giao vien");
        tuDien.Add("Book", "Quyen sach");
        tuDien.Add("Computer", "May tinh");
        Console.WriteLine("Nhap tu tieng Anh can tra nghia: ");
        string tuKhoa = Console.ReadLine();
        if (tuDien.TryGetValue(tuKhoa, out string nghiaViet))
        {
            Console.WriteLine($"Nghia cua tu '{tuKhoa}' la: {nghiaViet}");
        }
        else
        {
            Console.WriteLine($"(!) Rat tiec, tu dien chua cap nhat tu: {tuKhoa}");
        }
        Console.WriteLine("\n--- Cac tu dang co trong he thong ---");
        foreach (KeyValuePair<string, string> item in tuDien)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }
    }
}