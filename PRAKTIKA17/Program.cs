using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace PRAKTIKA17
{
    //задание 1
    struct Color
    {
        private int r;
        private int g;
        private int b;
        public int R
        {
            get { return r; }
            set { r = value > 0 && value <= 255 ? value : 0; }
        }
        public int G
        {
            get { return g; }
            set { g = value > 0 && value <= 255 ? value : 0; }
        }

        public int B
        {
            get { return b; }
            set { b = value > 0 && value <= 255 ? value : 0; }
        }
        public Color(int r, int g, int b)
        {
            this.r = r; this.g = g; this.b = b;
        }
        public override string ToString()
        {
            return $"{r}, {g}, {b}";
        }
    }

    //задание 2
    class Order
    {
        public int Id { get; set; }
        public decimal Total { get; set; }
    }

    //задание 3
    [Flags] enum FilceAcces { None, REad, Write, Execute }
    struct File
    {
        public FileAccess Permissions { get; set; }
        public bool CanRead()
        {
            if (Permissions.HasFlag(FileAccess.Read))
                return true;
            return false;
        }
        public bool CanWrite()
        {
            if (Permissions.HasFlag(FileAccess.Write))
                return true;
            return false;
        }
    }

    //задание 4
    struct Weather
    {
        public string City { get; set; }
        public double? Temperature { get; set; }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"{City}: ");
            if (Temperature != null)
                sb.Append(Temperature);
            else
                sb.Append("нет данных");
            return sb.ToString();
        }
    }

    //задание 5
    enum EmployeeStatus { Active, OnLeave, Terminated }
    class Employee
    {
        public string Name { get; set; }
        public DateTime? HireDate { get; set; }
        public EmployeeStatus Status { get; set; }

        public int GetYearWorked()
        {
            return HireDate.HasValue ? DateTime.Now.Year - HireDate.Value.Year : -1;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"{Name}, статус: {Status}, стаж: ");
            if (HireDate == null)
                sb.Append("не указан");
            else
                sb.Append(HireDate);
            return sb.ToString();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //задание 1
            var c1 = new Color(255, 128, 0);
            var c2 = c1;
            c2.R = 100;
            Console.WriteLine(c1);
            Console.WriteLine(c2);
            Console.WriteLine();

            //задание 2
            var order1 = new Order { Id = 1001, Total = 1500.50m };
            var order2 = order1;
            order2.Total = 2000.00m;
            Console.WriteLine(order1.Total);
            Console.WriteLine();

            //задание 3
            var f = new File { Permissions = FileAccess.Read | FileAccess.Write };
            Console.WriteLine(f.CanRead());
            Console.WriteLine(f.CanWrite());
            Console.WriteLine();

            //задание 4
            var w1 = new Weather { City = "Москва", Temperature = 22.5 };
            var w2 = new Weather { City = "Сочи", Temperature = null };
            Console.WriteLine(w1);
            Console.WriteLine(w2);
            Console.WriteLine(w2.Temperature ?? -999);
            Console.WriteLine();

            //задание 5
            var emp = new Employee
            {
                Name = "Пётр",
                HireDate = new DateTime(2020, 3, 15),
                Status = EmployeeStatus.Active
            };
            Console.WriteLine(emp.GetYearWorked());
            emp.HireDate = null;
            Console.WriteLine(emp.GetYearWorked());
            Console.WriteLine(emp);
        }
    }
}