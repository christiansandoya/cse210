using System;

class Program
{
    static void Main(string[] args)
    {
        Address johnAddress = new Address("742 Evergreen Terrace", "Salt Lake City", "UT", "USA");
        Customer johnCustomer = new Customer("John Doe", johnAddress);

        Product laptop = new Product("PRD-101", "Laptop", 850.00);
        laptop.SetQuantity(1);

        Product tablet = new Product("PRD-102", "Tablet", 300.00);
        tablet.SetQuantity(2);

        Order order1 = new Order(johnCustomer);
        order1.AddProduct(laptop);
        order1.AddProduct(tablet);

        DisplayOrder(order1);

        Address christianAddress = new Address("Av. Pardo y Aliaga 640", "Lima", "Lima", "Peru");
        Customer christianCustomer = new Customer("Christian Sandoya", christianAddress);

        Product earbuds = new Product("PRD-201", "Wireless Earbuds", 120.00);
        earbuds.SetQuantity(1);

        Product phone = new Product("PRD-202", "Smartphone", 550.00);
        phone.SetQuantity(1);

        Product smartwatch = new Product("PRD-203", "Smartwatch", 200.00);
        smartwatch.SetQuantity(2);

        Order order2 = new Order(christianCustomer);
        order2.AddProduct(earbuds);
        order2.AddProduct(phone);
        order2.AddProduct(smartwatch);

        DisplayOrder(order2);
    }

    static void DisplayOrder(Order order)
    {
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine("");
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine("");
        Console.WriteLine($"Total Cost: ${order.GetTotalCost():F2}\n");
        Console.WriteLine("----------------------------------------\n");
    }
}