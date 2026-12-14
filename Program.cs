using SantasList;

var list = new SantaList();
while (true)
{
    Console.WriteLine("\nSanta's List\n1. View all names including status\n2. Add a name (either naughty or nice)\n3. Exit");
    Console.Write("Choose an option: ");
    var choice = Console.ReadLine();
    if (!Console.IsOutputRedirected) Console.Clear();
    if (choice is null or "3")
    {
        Console.WriteLine("Goodbye!");
        return;
    }

    switch (choice)
    {
        case "1":
            foreach (var person in list.GetAll())
                Console.WriteLine($"{person.Name}: {person.Status.ToString().ToLowerInvariant()}");
            break;
        case "2":
            Console.Write("First name: ");
            var name = Console.ReadLine();
            if (name is null) return;
            Console.Write("Status (naughty or nice): ");
            var input = Console.ReadLine();
            if (input is null) return;
            Status status;
            switch (input.Trim().ToLowerInvariant())
            {
                case "naughty": status = Status.Naughty; break;
                case "nice": status = Status.Nice; break;
                default:
                    Console.WriteLine("Please enter naughty or nice.");
                    Console.Write("Press Enter to return to the menu...");
                    if (Console.ReadLine() is null) return;
                    if (!Console.IsOutputRedirected) Console.Clear();
                    continue;
            }
            try
            {
                list.Add(name, status);
                Console.WriteLine("Name added!");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(exception.Message);
            }
            break;
        default:
            Console.WriteLine("Please choose 1, 2, or 3.");
            break;
    }
    Console.Write("Press Enter to return to the menu...");
    if (Console.ReadLine() is null) return;
    Console.Clear();
}
