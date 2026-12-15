using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Main Street", "Rexburg", "Idaho", "USA");

        Customer customer1 = new Customer("John Smith", address1);

        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Keyboard", "101", 50, 1));
        order1.AddProduct(new Product("Mouse", "102", 25, 2));
        order1.AddProduct(new Product("Monitor", "103", 200, 1));

        Address address2 = new Address(
            "456 King Street", "Toronto", "Ontario", "Canada");

        Customer customer2 = new Customer("David Brown", address2);

        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Headphones", "104", 75, 1));
        order2.AddProduct(new Product("USB Cable", "105", 10, 3));

        Console.WriteLine("Order 1");
        Console.WriteLine();

        Console.WriteLine("Packing Label:");
        Console.WriteLine(order1.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order1.GetShippingLabel());

        Console.WriteLine($"Total Cost: ${order1.GetTotalCost():F2}");

        Console.WriteLine();

        Console.WriteLine("Order 2");
        Console.WriteLine();

        Console.WriteLine("Packing Label:");
        Console.WriteLine(order2.GetPackingLabel());

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order2.GetShippingLabel());

        Console.WriteLine($"Total Cost: ${order2.GetTotalCost():F2}");
    }
}