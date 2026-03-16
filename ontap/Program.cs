// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Generic;
using System.Linq;

public class Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public double Price { get; set; }
    public string? Category { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        // Tạo danh sách sản phẩm
        List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 1500, Category = "Electronics" },
            new Product { Id = 2, Name = "Book", Price = 20, Category = "Education" },
            new Product { Id = 3, Name = "Phone", Price = 800, Category = "Electronics" },
            new Product { Id = 4, Name = "Shirt", Price = 50, Category = "Clothing" },
            new Product { Id = 5, Name = "Chair", Price = 200, Category = "Furniture" },
            new Product { Id = 6, Name = "Mouse", Price = 30, Category = "Electronics" }
        };

        while (true)
        {
            Console.WriteLine("\n--- Menu Ôn Tập ---");
            Console.WriteLine("1. Bài 1 - Class Product");
            Console.WriteLine("2. Bài 2 - Danh sách sản phẩm");
            Console.WriteLine("3. Bài 3 - LINQ");
            Console.WriteLine("4. Bài 4 - Thống kê");
            Console.WriteLine("5. Thoát");
            Console.Write("Chọn bài (1-5): ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("\nBài 1: Đã tạo class Product với các thuộc tính Id, Name, Price, Category.");
                    break;
                case "2":
                    Console.WriteLine("\nBài 2: Danh sách sản phẩm:");
                    foreach (var p in products)
                    {
                        Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Category: {p.Category}");
                    }
                    break;
                case "3":
                    LinqMenu(products);
                    break;
                case "4":
                    Console.WriteLine("\nBài 4: Thống kê");
                    double total = products.Sum(p => p.Price);
                    double average = products.Average(p => p.Price);
                    Console.WriteLine($"Tổng giá trị sản phẩm: {total}");
                    Console.WriteLine($"Giá trung bình: {average:F2}");
                    break;
                case "5":
                    Console.WriteLine("Thoát chương trình.");
                    return;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại.");
                    break;
            }
        }
    }

    static void LinqMenu(List<Product> products)
    {
        while (true)
        {
            Console.WriteLine("\n--- Bài 3: LINQ ---");
            Console.WriteLine("a. Lấy sản phẩm giá > 500");
            Console.WriteLine("b. Sắp xếp theo Price tăng dần");
            Console.WriteLine("c. Lấy 3 sản phẩm rẻ nhất");
            Console.WriteLine("d. Tìm kiếm theo tên");
            Console.WriteLine("e. Quay lại menu chính");
            Console.Write("Chọn (a-e): ");
            string subChoice = Console.ReadLine();

            switch (subChoice.ToLower())
            {
                case "a":
                    var expensive = products.Where(p => p.Price > 500);
                    Console.WriteLine("\nSản phẩm giá > 500:");
                    foreach (var p in expensive)
                    {
                        Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}");
                    }
                    break;
                case "b":
                    var sorted = products.OrderBy(p => p.Price);
                    Console.WriteLine("\nSản phẩm sắp xếp theo giá tăng dần:");
                    foreach (var p in sorted)
                    {
                        Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}");
                    }
                    break;
                case "c":
                    var cheapest = products.OrderBy(p => p.Price).Take(3);
                    Console.WriteLine("\n3 sản phẩm rẻ nhất:");
                    foreach (var p in cheapest)
                    {
                        Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}");
                    }
                    break;
                case "d":
                    Console.Write("Nhập tên sản phẩm cần tìm: ");
                    string search = Console.ReadLine();
                    var found = products.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
                    Console.WriteLine($"\nKết quả tìm kiếm cho '{search}':");
                    if (found.Any())
                    {
                        foreach (var p in found)
                        {
                            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Category: {p.Category}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Không tìm thấy sản phẩm nào.");
                    }
                    break;
                case "e":
                    return;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ.");
                    break;
            }
        }
    }
}
