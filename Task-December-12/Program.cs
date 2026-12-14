#region task 1
/*
  Student adlı class yaradın.
Tələblər:
FirstName
LastName
Age
GroupName
PrintInfo() adlı method yaradın. Tələbənin bütün məlumatlarını ekrana çıxarın.
Ən azı 3 fərqli Student object yaradın.
*/


//using System;

//Student student1 = new Student();
//student1.FirstName = "Eldar";
//student1.LastName = "Mustafayev";
//student1.Age = 21;
//student1.GroupName = "SE201";

//Student student2 = new Student();
//student2.FirstName = "Ayxan";
//student2.LastName = "Mirzayev";
//student2.Age = 20;
//student2.GroupName = "SE202";

//Student student3 = new Student();
//student3.FirstName = "Orxan";
//student3.LastName = "Memmedov";
//student3.Age = 22;
//student3.GroupName = "SE203";

//student1.PrintInfo();
//student2.PrintInfo();
//student3.PrintInfo();

//class Student
//{
//    public string FirstName;
//    public string LastName;
//    public int Age;
//    public string GroupName;


//    public void PrintInfo()
//    {
//        Console.WriteLine($"First Name: {FirstName}");
//        Console.WriteLine($"Last Name: {LastName}");
//        Console.WriteLine($"Age: {Age}");
//        Console.WriteLine($"Group Name: {GroupName}");
//    }

//}

#endregion

#region task 2
/*
  Car adlı class yaradın.
Tələblər:
Brand
Model
Color
Year
Speed
Method-lar:
Start() — avtomobilin işə düşdüyünü bildirsin.
Stop() — avtomobilin dayandığını bildirsin.
ShowInfo() — avtomobilin məlumatlarını göstərsin.
Bütün məlumatları constructor vasitəsilə təyin edin.
*/

//using System;

//class Car
//{
//    public string Brand;
//    public string Model;
//    public string Color;
//    public int Year;
//    public int Speed;

//    public Car(string brand, string model, string color, int year, int speed)
//    {
//        Brand = brand;
//        Model = model;
//        Color = color;
//        Year = year;
//        Speed = speed;
//    }

//    public void Start()
//    {
//        Console.WriteLine($"{Brand} {Model} işə düşdü.");
//    }

//    public void Stop()
//    {
//        Console.WriteLine($"{Brand} {Model} dayandı.");
//    }

//    public void ShowInfo()
//    {
//        Console.WriteLine("--- Avtomobil məlumatları ---");
//        Console.WriteLine($"Brand: {Brand}");
//        Console.WriteLine($"Model: {Model}");
//        Console.WriteLine($"Color: {Color}");
//        Console.WriteLine($"Year: {Year}");
//        Console.WriteLine($"Speed: {Speed} km/h");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Car car = new Car("BMW", "M5", "Qara", 2022, 250);

//        car.ShowInfo();
//        car.Start();
//        car.Stop();
//    }
//}


#endregion

#region task 3
/*
  Rectangle adlı class yaradın.
Tələblər:
Width
Height
Method-lar:
CalculateArea() — düzbucaqlının sahəsini hesablasın.
CalculatePerimeter() — perimetrini hesablasın.
Constructor vasitəsilə Width və Height dəyərlərini qəbul edin.
*/

//using System;

//class Rectangle
//{
//    public double Width;
//    public double Height;

//    public Rectangle(double width, double height)
//    {
//        Width = width;
//        Height = height;
//    }

//    public double CalculateArea()
//    {
//        return Width * Height;
//    }

//    public double CalculatePerimeter()
//    {
//        return 2 * (Width + Height);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Rectangle rectangle = new Rectangle(5, 3);

//        Console.WriteLine($"Area: {rectangle.CalculateArea()}");
//        Console.WriteLine($"Perimeter: {rectangle.CalculatePerimeter()}");
//    }
//}
#endregion

#region task 4
/*
   Book adlı class yaradın.
Field-lər:
Title
Author
PageCount
Price
Tələblər:Parameterless constructor yaradın.Yalnız Title qəbul edən constructor yaradın.Bütün məlumatları qəbul edən constructor yaradın.ShowInfo() method-u yaradın.3 fərqli constructor-dan istifadə edərək object-lər yaradın.
*/

//using System;

//class Book
//{
//    public string Title;
//    public string Author;
//    public int PageCount;
//    public double Price;

//    public Book()
//    {
//        Title = "Unknown";
//        Author = "Unknown";
//        PageCount = 0;
//        Price = 0;
//    }

//    public Book(string title)
//    {
//        Title = title;
//        Author = "Unknown";
//        PageCount = 0;
//        Price = 0;
//    }

//    public Book(string title, string author, int pageCount, double price)
//    {
//        Title = title;
//        Author = author;
//        PageCount = pageCount;
//        Price = price;
//    }

//    public void ShowInfo()
//    {
//        Console.WriteLine($"Title: {Title}");
//        Console.WriteLine($"Author: {Author}");
//        Console.WriteLine($"PageCount: {PageCount}");
//        Console.WriteLine($"Price: {Price} AZN");
//        Console.WriteLine();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Book book1 = new Book();
//        Book book2 = new Book("Sehrli Dag");
//        Book book3 = new Book("Mehebbet", "Mirze Celil", 320, 12.5);

//        book1.ShowInfo();
//        book2.ShowInfo();
//        book3.ShowInfo();
//    }
//}
#endregion

#region task 5
/*
   Employee adlı class yaradın.
Field-lər:
Id
FullName
Salary
Department
Tələblər:
Parametrli constructor yaradın.
IncreaseSalary(decimal amount) method-u yazın.
CalculateAnnualSalary() method-u yazın.
ShowInfo() method-u yazın.
3 employee yaradın və maaşlarını artırın.
*/

//using System;

//class Employee
//{
//    public int Id;
//    public string FullName;
//    public decimal Salary;
//    public string Department;

//    public Employee(int id, string fullName, decimal salary, string department)
//    {
//        Id = id;
//        FullName = fullName;
//        Salary = salary;
//        Department = department;
//    }

//    public void IncreaseSalary(decimal amount)
//    {
//        Salary += amount;
//    }

//    public decimal CalculateAnnualSalary()
//    {
//        return Salary * 12;
//    }

//    public void ShowInfo()
//    {
//        Console.WriteLine($"Id: {Id}");
//        Console.WriteLine($"FullName: {FullName}");
//        Console.WriteLine($"Salary: {Salary} AZN");
//        Console.WriteLine($"Annual Salary: {CalculateAnnualSalary()} AZN");
//        Console.WriteLine($"Department: {Department}");
//        Console.WriteLine();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Employee emp1 = new Employee(1, "Ali Aliyev", 1500m, "IT");
//        Employee emp2 = new Employee(2, "Leyla Hesenova", 1800m, "HR");
//        Employee emp3 = new Employee(3, "Murad Quliyev", 2200m, "Finance");

//        Console.WriteLine("--- Artımdan əvvəl ---");
//        emp1.ShowInfo();
//        emp2.ShowInfo();
//        emp3.ShowInfo();

//        emp1.IncreaseSalary(200m);
//        emp2.IncreaseSalary(300m);
//        emp3.IncreaseSalary(250m);

//        Console.WriteLine("--- Artımdan sonra ---");
//        emp1.ShowInfo();
//        emp2.ShowInfo();
//        emp3.ShowInfo();
//    }
//}
#endregion

#region task 6
/*
   Circle adlı class yaradın.
Field:
- Radius
Method-lar:
CalculateArea() — dairənin sahəsini hesablasın.
CalculateCircumference() — çevrənin uzunluğunu hesablasın.
ShowInfo() — radius, sahə və çevrə uzunluğunu göstərsin.
Qeyd: \(\pi = 3.14\)
*/

//using System;

//class Circle
//{
//    public double Radius;
//    private const double Pi = 3.14;

//    public Circle(double radius)
//    {
//        Radius = radius;
//    }

//    public double CalculateArea()
//    {
//        return Pi * Radius * Radius;
//    }

//    public double CalculateCircumference()
//    {
//        return 2 * Pi * Radius;
//    }

//    public void ShowInfo()
//    {
//        Console.WriteLine($"Radius: {Radius}");
//        Console.WriteLine($"Area: {CalculateArea()}");
//        Console.WriteLine($"Circumference: {CalculateCircumference()}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Circle circle = new Circle(5);

//        circle.ShowInfo();
//    }
//}
#endregion

#region task 7 
/*
   BankAccount adlı class yaradın.
Field-lər:
AccountNumber
OwnerName
Balance
Method-lar:
Deposit(decimal amount)
Withdraw(decimal amount)
ShowBalance()
Şərtlər:
Mənfi məbləğ qəbul edilməsin.
Balansdan artıq pul çıxarmaq mümkün olmasın.
İki fərqli bank hesabı yaradin;
*/

//using System;

//class BankAccount
//{
//    public string AccountNumber;
//    public string OwnerName;
//    public decimal Balance;

//    public BankAccount(string accountNumber, string ownerName, decimal balance)
//    {
//        AccountNumber = accountNumber;
//        OwnerName = ownerName;
//        Balance = balance;
//    }

//    public void Deposit(decimal amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("Xeta: Mebleğ müsbet olmalıdır.");
//            return;
//        }

//        Balance += amount;
//        Console.WriteLine($"{amount} AZN hesaba elave edildi.");
//    }

//    public void Withdraw(decimal amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("Xeta: Mebleğ müsbet olmalıdır.");
//            return;
//        }

//        if (amount > Balance)
//        {
//            Console.WriteLine("Xeta: Balans kifayet etmir.");
//            return;
//        }

//        Balance -= amount;
//        Console.WriteLine($"{amount} AZN hesabdan çıxarıldı.");
//    }

//    public void ShowBalance()
//    {
//        Console.WriteLine($"Hesab: {AccountNumber} | Sahibi: {OwnerName} | Balans: {Balance} AZN");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        BankAccount account1 = new BankAccount("AZ001", "Ali Aliyev", 500m);
//        BankAccount account2 = new BankAccount("AZ002", "Leyla Hesenova", 1000m);

//        account1.ShowBalance();
//        account1.Deposit(200m);
//        account1.Withdraw(100m);
//        account1.Withdraw(1000m);
//        account1.Deposit(-50m);
//        account1.ShowBalance();

//        Console.WriteLine();

//        account2.ShowBalance();
//        account2.Withdraw(300m);
//        account2.Deposit(0m);
//        account2.ShowBalance();
//    }
//}
#endregion

#region task 8 
/*
   Product adlı class yaradın.
Field-lər:
Id
Name
Price
Stock
Method-lar:
Sell(int quantity) — məhsul satılsın.
Restock(int quantity) — anbara məhsul əlavə edilsin.
CalculateTotalValue() — anbardakı məhsulların ümumi dəyərini hesablasın.
ShowInfo() — məhsul haqqında məlumatları göstərsin.
Şərtlər:
Qiymət 0-dan böyük olmalıdır.
Stock mənfi ola bilməz.
Mövcud stokdan artıq satış edilməsin.
*/

//using System;

//class Product
//{
//    public int Id;
//    public string Name;
//    public decimal Price;
//    public int Stock;

//    public Product(int id, string name, decimal price, int stock)
//    {
//        if (price <= 0)
//        {
//            throw new ArgumentException("Qiymet 0-dan böyük olmalıdır.");
//        }

//        if (stock < 0)
//        {
//            throw new ArgumentException("Stock menfi ola bilmez.");
//        }

//        Id = id;
//        Name = name;
//        Price = price;
//        Stock = stock;
//    }

//    public void Sell(int quantity)
//    {
//        if (quantity <= 0)
//        {
//            Console.WriteLine("Xeta: Miqdar müsbet olmalıdır.");
//            return;
//        }

//        if (quantity > Stock)
//        {
//            Console.WriteLine($"Xeta: Stokda yalnız {Stock} eded var.");
//            return;
//        }

//        Stock -= quantity;
//        Console.WriteLine($"{quantity} eded {Name} satıldı.");
//    }

//    public void Restock(int quantity)
//    {
//        if (quantity <= 0)
//        {
//            Console.WriteLine("Xeta: Miqdar müsbet olmalıdır.");
//            return;
//        }

//        Stock += quantity;
//        Console.WriteLine($"{quantity} eded {Name} anbara elave edildi.");
//    }

//    public decimal CalculateTotalValue()
//    {
//        return Price * Stock;
//    }

//    public void ShowInfo()
//    {
//        Console.WriteLine($"Id: {Id}");
//        Console.WriteLine($"Name: {Name}");
//        Console.WriteLine($"Price: {Price} AZN");
//        Console.WriteLine($"Stock: {Stock}");
//        Console.WriteLine($"Total Value: {CalculateTotalValue()} AZN");
//        Console.WriteLine();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Product product = new Product(1, "Laptop", 1200m, 10);

//        product.ShowInfo();

//        product.Sell(3);
//        product.Sell(20);
//        product.Restock(5);
//        product.Restock(-2);

//        product.ShowInfo();
//    }
//}
#endregion



