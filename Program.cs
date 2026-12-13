namespace cs12_hw
{
    internal class Program
    {
        //4
        static int SumDigits(int num)
        {
            int sum = 0;
            while (num > 0)
            {
                sum += num % 10;
                num /= 10;
            }
            return sum;
        }
        static void Main(string[] args)
        {
            Firm[] firms =
            {
                new Firm
                {
                    Name = "Nike",
                    FoundationDate = new DateTime(1980, 12, 12),
                    BusinessProfile = "Clothing",
                    Director = "John Pork",
                    EmployeesCount = 1000,
                    Address = "London"
                },
                new Firm
                {
                    Name = "Good IT",
                    FoundationDate = new DateTime(2026, 12, 12),
                    BusinessProfile = "IT",
                    Director = "Vova Volodimirovich",
                    EmployeesCount = 2,
                    Address = "Zhitomir"
                },
                new Firm
                {
                    Name = "Markenting Food Gods",
                    FoundationDate = new DateTime(1703, 12, 12),
                    BusinessProfile = "Marketing",
                    Director = "Odyssey White",
                    EmployeesCount = 250,
                    Address = "Athens"
                }
            };
            //1 & 2
            var result1 = firms.ToList();
            Console.WriteLine("1:");
            foreach (var f in result1)
            {
                Console.WriteLine(f.Name);
            }
            var result2 = firms.Where(f => f.Name.Contains("Food"));
            Console.WriteLine("2:");
            foreach (var f in result2)
            {
                Console.WriteLine(f.Name);
            }
            var result3 = firms.Where(f => f.BusinessProfile == "Marketing");
            Console.WriteLine("3:");
            foreach (var f in result3)
            {
                Console.WriteLine(f.Name);
            }
            var result4 = firms.Where(f => f.BusinessProfile == "Marketing" || f.BusinessProfile == "IT");
            Console.WriteLine("4:");
            foreach (var f in result4)
            {
                Console.WriteLine(f.Name);
            }
            var result5 = firms.Where(f => f.EmployeesCount > 100);
            Console.WriteLine("5:");
            foreach (var f in result5)
            {
                Console.WriteLine(f.Name);
            }
            var result6 = firms.Where(f => f.EmployeesCount >= 100 && f.EmployeesCount <= 300);
            Console.WriteLine("6:");
            foreach (var f in result6)
            {
                Console.WriteLine(f.Name);
            }
            var result7 = firms.Where(f => f.Address.Contains("London"));
            Console.WriteLine("7:");
            foreach (var f in result7)
            {
                Console.WriteLine(f.Name);
            }
            var result8 = firms.Where(f => f.Director.Split(' ').Last() == "White");
            Console.WriteLine("8:");
            foreach (var f in result8)
            {
                Console.WriteLine(f.Name);
            }
            var result9 = firms.Where(f => f.FoundationDate < DateTime.Now.AddYears(-2));
            Console.WriteLine("9:");
            foreach (var f in result9)
            {
                Console.WriteLine(f.Name);
            }
            var result10 = firms.Where(f => (DateTime.Now - f.FoundationDate).Days == 123);
            Console.WriteLine("10:");
            foreach (var f in result10)
            {
                Console.WriteLine(f.Name);
            }
            var result11 = firms.Where(f => f.Director.Split(' ').Last() == "Black" && f.Name.Contains("White"));
            Console.WriteLine("11:");
            foreach (var f in result11)
            {
                Console.WriteLine(f.Name);
            }
            //3
            firms[0].Employees.Add(new Employee
            {
                FullName = "Nike Niker",
                Position = "Manager",
                Phone = "1234",
                Email = "nike@niker.com",
                Salary = 12
            });

            firms[1].Employees.Add(new Employee
            {
                FullName = "Petya Vasilich",
                Position = "Developer",
                Phone = "4567",
                Email = "petya@vasilich.com",
                Salary = 400000
            });

            firms[2].Employees.Add(new Employee
            {
                FullName = "Food Expert",
                Position = "Manager",
                Phone = "564738",
                Email = "food@expert.com",
                Salary = 5000
            });

            var result12 = firms.Where(f => f.Name == "Good IT").SelectMany(f => f.Employees);
            foreach (var e in result12)
            {
                Console.WriteLine(e.FullName);
            }
            var result13 = firms.Where(f => f.Name == "Good IT").SelectMany(f => f.Employees).Where(e => e.Salary > 4500);
            foreach (var e in result13)
            {
                Console.WriteLine(e.FullName);
            }
            var result14 = firms.SelectMany(f => f.Employees).Where(e => e.Position == "Manager");
            foreach (var e in result14)
            {
                Console.WriteLine(e.FullName);
            }
            var result15 = firms.SelectMany(f => f.Employees).Where(e => e.Phone.StartsWith("23"));
            foreach (var e in result15)
            {
                Console.WriteLine(e.FullName);
            }
            var result16 = firms.SelectMany(f => f.Employees).Where(e => e.Email.StartsWith("di"));
            foreach (var e in result16)
            {
                Console.WriteLine(e.FullName);
            }
            var result17 = firms.SelectMany(f => f.Employees).Where(e => e.FullName.Split(' ')[0] == "Lionel");

            //4
            int[] numbers = { 11, 22, 33, 44, 55, 111 };
            var ascending = numbers.OrderBy(n => SumDigits(n));
            var descending = numbers.OrderByDescending(n => SumDigits(n));
            Console.WriteLine("Ascending:");
            foreach (var n in ascending)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine("Descending:");
            foreach (var n in descending)
            {
                Console.WriteLine(n);
            }
        }
    }
}
