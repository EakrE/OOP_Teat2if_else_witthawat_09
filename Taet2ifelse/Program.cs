using System;

class Program
{
    static void Main(string[] args)
    {
        // ขอให้ผู้ใช้กรอกอายุ
        Console.Write("กรุณากรอกอายุ: ");

        // อ่านค่าที่ผู้ใช้กรอกมาและแปลงเป็นจำนวนเต็ม (int)
        int age = int.Parse(Console.ReadLine());

        // ตรวจสอบช่วงอายุและแสดงผลตามช่วงที่เหมาะสม
        if (age < 13)
        {
            // ถ้าอายุน้อยกว่า 13 ปี จะเป็น "Child"
            Console.WriteLine("Child");
        }
        else if (age < 20)
        {
            // ถ้าอายุ 13 - 19 ปี จะเป็น "Teenager"
            Console.WriteLine("Teenager");
        }
        else if (age < 60)
        {
            // ถ้าอายุ 20 - 59 ปี จะเป็น "Adult"
            Console.WriteLine("Adult");
        }
        else
        {
            // ถ้าอายุ 60 ปีขึ้นไป จะเป็น "Senior"
            Console.WriteLine("Senior");
        }
    }
}
