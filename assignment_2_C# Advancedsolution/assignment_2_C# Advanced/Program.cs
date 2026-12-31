using System;
using System.Collections.Generic;

namespace assignment_2_C__Advanced;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; } // "Electronics", "Clothing", "Food", "Books"
    public double Price { get; set; }
    public int Stock { get; set; }
}

internal class Program
{
    // Func<Product, bool>: takes a product and returns true/false.
    // The filter is passed in by the caller, so new search rules
    // can be added without modifying this method.
    static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new();

        foreach (Product product in products)
        {
            if (filter(product))
                result.Add(product);
        }

        return result;
    }

    // Action<Product>: does something with a product and returns nothing.
    // Used because printing needs no return value; the caller picks the format.
    static void PrintReport(List<Product> products, Action<Product> print)
    {
        foreach (Product product in products)
            print(product);
    }

    // Func<Product, string>: takes a product and returns a string.
    // Used because each product is converted into a new value.
    static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
    {
        List<string> result = new();

        foreach (Product product in products)
            result.Add(transform(product));

        return result;
    }

    // Predicate<Product>: takes a product and always returns bool.
    // It is the built-in delegate made for testing a condition.
    static List<Product> FilterProducts(List<Product> products, Predicate<Product> match)
    {
        List<Product> result = new();

        foreach (Product product in products)
        {
            if (match(product))
                result.Add(product);
        }

        return result;
    }

    static void Main()
    {
        List<Product> catalog = new()
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
            new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
            new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
            new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
            new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
            new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
            new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
            new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
            new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
            new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
        };

        Console.WriteLine("--- Electronics ---");
        foreach (Product p in SearchProducts(catalog, p => p.Category == "Electronics"))
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

        Console.WriteLine("\n--- Under $50 ---");
        foreach (Product p in SearchProducts(catalog, p => p.Price < 50))
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

        Console.WriteLine("\n--- In Stock ---");
        foreach (Product p in SearchProducts(catalog, p => p.Stock > 0))
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

        Console.WriteLine("\n--- Clothing Under $100 ---");
        foreach (Product p in SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100))
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

        Console.WriteLine("\n--- Short Report ---");
        PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

        Console.WriteLine("\n--- Detailed Report ---");
        PrintReport(catalog, p => Console.WriteLine(
            $"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

        Console.WriteLine("\n--- Summary List ---");
        List<string> summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
        foreach (string summary in summaries)
            Console.WriteLine(summary);

        Console.WriteLine("\n--- Price Labels ---");
        List<string> labels = TransformProducts(catalog,
            p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
        foreach (string label in labels)
            Console.WriteLine(label);

        Console.WriteLine("\n--- Low-Stock Alert ---");
        List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
        foreach (Product item in lowStock)
            Console.WriteLine($"[LOW STOCK] {item.Name}: only {item.Stock} left!");
    }
}