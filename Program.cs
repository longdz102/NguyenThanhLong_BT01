using System;
using System.Text;

namespace NguyenThanhLong_BT01
{
    public class PhuongTrinhBac1
    {
        protected double b;
        protected double c;

        public PhuongTrinhBac1(double b, double c)
        {
            this.b = b;
            this.c = c;
        }

        public virtual void Giai()
        {
            if (b == 0)
            {
                if (c == 0)
                {
                    Console.WriteLine("Phuong trinh vo so nghiem.");
                }
                else
                {
                    Console.WriteLine("Phuong trinh vo nghiem.");
                }
            }
            else
            {
                double x = -c / b;
                Console.WriteLine($"Phuong trinh co nghiem duy nhat la x = {x}");
            }
        }
    }

    public class PhuongTrinhBac2 : PhuongTrinhBac1
    {
        private double a;

        public PhuongTrinhBac2(double a, double b, double c) : base(b, c)
        {
            this.a = a;
        }

        public override void Giai()
        {
            if (a == 0)
            {
                Console.WriteLine("a = 0, phuong trinh tro ve 1:");
                base.Giai();
            }
            else
            {
                double delta = b * b - 4 * a * c;

                if (delta < 0)
                {
                    Console.WriteLine("Phuong trinh vo nghiem.");
                }
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    Console.WriteLine($"Phuong trinh co nghiem kep la x1 = x2 = {x}");
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine("Phuong trinh co 2 nghiem phan biet:");
                    Console.WriteLine($"x1 = {x1}");
                    Console.WriteLine($"x2 = {x2}");
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // ĐÃ SỬA LỖI Ở DÒNG DƯỚI ĐÂY (Thêm dấu " vào cuối)
            Console.WriteLine("--- CHƯƠNG TRÌNH GIẢI PHƯƠNG TRÌNH BẬC 2 (OOP) ---");
            Console.WriteLine("Dạng: ax^2 + bx + c = 0");

            try
            {
                Console.Write("Nhap a: ");
                double a = double.Parse(Console.ReadLine());
                Console.Write("Nhap b: ");
                double b = double.Parse(Console.ReadLine());
                Console.Write("Nhap c: ");
                double c = double.Parse(Console.ReadLine());
                Console.WriteLine("--------------------------------------------------");

                PhuongTrinhBac2 pt = new PhuongTrinhBac2(a, b, c);
                pt.Giai();
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Vui long nhap so hop le.");
            }

            Console.WriteLine("\nExit");
            Console.ReadKey();
        }
    }
}