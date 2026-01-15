using ConsoleApp21.Services;
{
    
IUserStorage storage = new JsonUserStorage();
UserService service = new UserService(storage);

service.Load();

while (true)
{
    Console.WriteLine("\n=== MENU ===");
    Console.WriteLine("1 - Add user");
    Console.WriteLine("2 - Show all");
    Console.WriteLine("3 - Find by id");
    Console.WriteLine("4 - Update name");
    Console.WriteLine("5 - Remove user");
    Console.WriteLine("6 - Search by name");
    Console.WriteLine("0 - Exit");
    Console.Write("Choose: ");

    string choice = Console.ReadLine() ?? "";

    if (choice == "0")
        break;

    switch (choice)
    {
        case "1":
            AddUser(service);
            break;

        case "2":
            ShowAll(service);
            break;

        case "3":
            FindById(service);
            break;

        case "4":
            UpdateName(service);
            break;

        case "5":
            RemoveUser(service);
            break;

        case "6":
            SearchByName(service);
            break;

        default:
            Console.WriteLine("Unknown command.");
            break;
    }
}

Console.WriteLine("Bye!");
    }

static void AddUser(UserService service)
{
    int id = ReadInt("Enter id: ");
    string name = ReadNonEmptyString("Enter name: ");

    bool ok = service.AddUser(id, name);
    Console.WriteLine(ok ? " User added." : " User already exists.");
}

static void ShowAll(UserService service)
{
    var users = service.GetAllUsersSortedById();

    bool any = false;
    foreach (var u in users)
    {
        any = true;
        Console.WriteLine($"Id: {u.Id}, Name: {u.Name}");
    }

    if (!any)
        Console.WriteLine("No users.");
}

static void FindById(UserService service)
{
    int id = ReadInt("Enter id: ");

    if (service.TryGetUser(id, out var user))
        Console.WriteLine($" Found: Id={user.Id}, Name={user.Name}");
    else
        Console.WriteLine(" User not found.");
}

static void UpdateName(UserService service)
{
    int id = ReadInt("Enter id: ");
    string newName = ReadNonEmptyString("Enter new name: ");

    bool ok = service.UpdateUserName(id, newName);
    Console.WriteLine(ok ? " Updated." : " User not found.");
}

static void RemoveUser(UserService service)
{
    int id = ReadInt("Enter id: ");

    bool ok = service.RemoveUser(id);
    Console.WriteLine(ok ? " Removed." : " User not found.");
}


static int ReadInt(string message)
{
    while (true)
    {
        Console.Write(message);
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int value))
            return value;

        Console.WriteLine(" Please enter a valid integer.");
    }
}

static string ReadNonEmptyString(string message)
{
    while (true)
    {
        Console.Write(message);
        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
            return input.Trim();

        Console.WriteLine(" Input cannot be empty.");
    }
}


static void SearchByName(UserService service)
{
    string query = ReadNonEmptyString("Enter name or part of name: ");

    var result = service.FindUsersByName(query);

    bool any = false;
    foreach (var u in result)
    {
        any = true;
        Console.WriteLine($"Id: {u.Id}, Name: {u.Name}");
    }

    if (!any)
        Console.WriteLine("No matches.");
}
