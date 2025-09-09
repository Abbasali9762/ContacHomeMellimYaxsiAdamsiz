using ConsoleApp10.Context;
using ConsoleApp10.Entities;

class Program
{
    public static void Main(string[] args)
    {
        using var context = new KontaktHomeDbContext();

        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Add Category");
            Console.WriteLine("2. Add Product");
            Console.WriteLine("3. Add Order");
            Console.WriteLine("4. Delete Category");
            Console.WriteLine("5. Delete Product");
            Console.WriteLine("6. Delete Order");
            Console.WriteLine("7. GetByID Category");
            Console.WriteLine("8. GetByID Product");
            Console.WriteLine("9. GetByID Order");
            Console.WriteLine("10. GetAll Categories");
            Console.WriteLine("11. GetAll Products");
            Console.WriteLine("12. GetAll Orders");
            Console.WriteLine("0. Exit\n");

            Console.Write("Choose an operation: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Category Name: ");
                    string cname = Console.ReadLine();
                    context.Categories.Add(new Category { Name = cname });
                    context.SaveChanges();
                    Console.WriteLine("Category Added!");
                    break;

                case 2:
                    Console.Write("Enter Product Name: ");
                    string pname = Console.ReadLine();
                    Console.Write("Enter Price: ");
                    decimal price = decimal.Parse(Console.ReadLine());
                    Console.Write("Enter CategoryId: ");
                    int catId = int.Parse(Console.ReadLine());

                    context.Products.Add(new Product { Name = pname, Price = price, CategoryId = catId });
                    context.SaveChanges();
                    Console.WriteLine("Product Added!");
                    break;

                case 3:
                    Console.Write("Enter ProductId: ");
                    int pid = int.Parse(Console.ReadLine());
                    context.Orders.Add(new Order { ProductId = pid });
                    context.SaveChanges();
                    Console.WriteLine("Order Added!");
                    break;

                case 4:
                    Console.Write("Enter CategoryId to delete: ");
                    int delCat = int.Parse(Console.ReadLine());
                    var cat = context.Categories.Find(delCat);
                    if (cat != null)
                    {
                        context.Categories.Remove(cat);
                        context.SaveChanges();
                        Console.WriteLine("Category Deleted!");
                    }
                    break;

                case 5:
                    Console.Write("Enter ProductId to delete: ");
                    int delProd = int.Parse(Console.ReadLine());
                    var prod = context.Products.Find(delProd);
                    if (prod != null)
                    {
                        context.Products.Remove(prod);
                        context.SaveChanges();
                        Console.WriteLine("Product Deleted!");
                    }
                    break;

                case 6:
                    Console.Write("Enter OrderId to delete: ");
                    int delOrder = int.Parse(Console.ReadLine());
                    var order = context.Orders.Find(delOrder);
                    if (order != null)
                    {
                        context.Orders.Remove(order);
                        context.SaveChanges();
                        Console.WriteLine("Order Deleted!");
                    }
                    break;

                case 7:
                    Console.Write("Enter CategoryId: ");
                    int cid = int.Parse(Console.ReadLine());
                    var category = context.Categories.Find(cid);
                    if (category != null)
                    {
                        Console.WriteLine($"Category: {category.Name}");
                        Console.WriteLine("Products (Lazy Loading):");
                        foreach (var p in category.Products)
                        {
                            Console.WriteLine($"- {p.Name} ({p.Price} AZN)");
                        }
                    }
                    break;

                case 8:
                    Console.Write("Enter ProductId: ");
                    int pid2 = int.Parse(Console.ReadLine());
                    var product = context.Products.Find(pid2);
                    if (product != null)
                    {
                        Console.WriteLine($"Product: {product.Name} - {product.Price} AZN, Category: {product.Category?.Name}");
                    }
                    break;

                case 9:
                    Console.Write("Enter OrderId: ");
                    int oid = int.Parse(Console.ReadLine());
                    var ord = context.Orders.Find(oid);
                    if (ord != null)
                    {
                        Console.WriteLine($"Order: {ord.Id}, Date: {ord.OrderDate}, Product: {ord.Product?.Name}");
                    }
                    break;

                case 10:
                    foreach (var c in context.Categories)
                    {
                        Console.WriteLine($"[{c.Id}] {c.Name}");
                    }
                    break;

                case 11:
                    foreach (var p in context.Products)
                    {
                        Console.WriteLine($"[{p.Id}] {p.Name} - {p.Price} AZN (Category: {p.Category?.Name})");
                    }
                    break;

                case 12:
                    foreach (var o in context.Orders)
                    {
                        Console.WriteLine($"[{o.Id}] Order Date: {o.OrderDate}, Product: {o.Product?.Name}");
                    }
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }
}
