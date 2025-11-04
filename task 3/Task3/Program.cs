Console.WriteLine("Bienvenido a mi lista de Contactes");


//names, lastnames, addresses, telephones, emails, ages, bestfriend
bool runing = true;
List<int> ids = new List<int>();
Dictionary<int, string> names = new Dictionary<int, string>();
Dictionary<int, string> lastnames = new Dictionary<int, string>();
Dictionary<int, string> addresses = new Dictionary<int, string>();
Dictionary<int, string> telephones = new Dictionary<int, string>();
Dictionary<int, string> emails = new Dictionary<int, string>();
Dictionary<int, int> ages = new Dictionary<int, int>();
Dictionary<int, bool> bestFriends = new Dictionary<int, bool>();


while (runing)
{
    
    Console.WriteLine(@"1. add contact      2. see contact    3. Search Contact      4. Modify Contact    5. Delete contact    6. exit");
    Console.WriteLine("Enter the number of the desired option");

    // Manejo de errores básico para la entrada del menú
    if (!int.TryParse(Console.ReadLine(), out int typeOption))
    {
        Console.WriteLine("Opción inválida. Por favor, digite un número.");
        continue; // Volver al inicio del ciclo
    }

    switch (typeOption)
    {
        case 1: //add contact
            {
                AddContact(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);
            }
            break;
        case 2: // see contact
            {
                ViewContacts(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);
            }
            break;
        case 3: // Search Contact
            {
                SearchContact(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);
            }
            break;
        case 4: // Modify Contact
            {
                ModifyContact(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);
            }
            break;
        case 5: // Delete Contact
            {
                DeleteContact(ids, names, lastnames, addresses, telephones, emails, ages, bestFriends);
            }
            break;
        case 6: // exit
            runing = false;
            Console.WriteLine("¡Thank you for using the contact list    !");
            break;
        default:
            Console.WriteLine("Option not recognized. Please try again.");
            break;
    }
    // Pause to allow the user to view the result before returning to the menu
    if (runing)
    {
        Console.WriteLine("\nPress any key to return to the menu...");
        Console.ReadKey();
    }
}

// --- Static Methods ---

// Displays the details of a specific contact 
static void DisplayContactDetails(int id, Dictionary<int, string> names, Dictionary<int, string> lastnames, Dictionary<int, string> addresses, Dictionary<int, string> telephones, Dictionary<int, string> emails, 
    Dictionary<int, int> ages, Dictionary<int, bool> bestFriends)
{
    if (names.ContainsKey(id))
    {
        string isBestFriendStr = bestFriends[id] ? "Yes" : "No";
        Console.WriteLine($"\n--- Contact Details (ID: {id}) ---");
        Console.WriteLine($"Name: {names[id]}");
        Console.WriteLine($"Lastname: {lastnames[id]}");
        Console.WriteLine($"Adresses: {addresses[id]}");
        Console.WriteLine($"Telephones: {telephones[id]}");
        Console.WriteLine($"Email: {emails[id]}");
        Console.WriteLine($"Age: {ages[id]}");
        Console.WriteLine($"Best Friend: {isBestFriendStr}");
        Console.WriteLine("--------------------------------------");
    }
    else
    {
        Console.WriteLine($"Error: No contact with ID was found   {id}.");
    }
}

// 1. add contact
static void AddContact(List<int> ids, Dictionary<int, string> names, Dictionary<int, string> lastnames, Dictionary<int, string> addresses, Dictionary<int, string> telephones, Dictionary<int, string> emails, 
    Dictionary<int, int> ages, Dictionary<int, bool> bestFriends)
{
    Console.WriteLine("\n--- Add New Contact ---");
    Console.WriteLine("Enter the person's name:");
    string name = Console.ReadLine();
    Console.WriteLine("Enter the person's last name:");
    string lastname = Console.ReadLine();
    Console.WriteLine("Enter the address:");
    string address = Console.ReadLine();
    Console.WriteLine("Enter the person's phone number:");
    string phone = Console.ReadLine();
    Console.WriteLine("Enter the person's email address:");
    string email = Console.ReadLine();

    // Validate and read the age
    int age;
    Console.WriteLine("Enter the person's age in numbers:");
    while (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
    {
        Console.WriteLine("Invalid age. Please enter a positive integer.:");
    }

    // Validate and read if it's a best friend
    int isBestFriendOption;
    Console.WriteLine("Specify if you are a best friend: 1. Yes, 2. No");
    while (!int.TryParse(Console.ReadLine(), out isBestFriendOption) || (isBestFriendOption != 1 && isBestFriendOption != 2))
    {
        Console.WriteLine("Specify if you are a best friend: 1. Yes, 2. No:");
    }
    bool isBestFriend = isBestFriendOption == 1;

    // Generate new ID 
    int id = ids.Count == 0 ? 1 : ids.Max() + 1;

    ids.Add(id);
    names.Add(id, name);
    lastnames.Add(id, lastname);
    addresses.Add(id, address);
    telephones.Add(id, phone);
    emails.Add(id, email);
    ages.Add(id, age);
    bestFriends.Add(id, isBestFriend);

    Console.WriteLine($"\n Contact '{name} {lastname}' (ID: {id}) successfully added.");
}

// 2. View Contacts
static void ViewContacts(List<int> ids, Dictionary<int, string> names, Dictionary<int, string> lastnames, Dictionary<int, string> addresses, Dictionary<int, string> telephones, Dictionary<int, string> emails, Dictionary<int, int> ages, Dictionary<int, bool> bestFriends)
{
    Console.WriteLine("\n--- Contact List ---");
    if (ids.Count == 0)
    {
        Console.WriteLine("The contact list is empty.");
        return;
    }

    //Encabezado 
    Console.WriteLine("{0,-4} | {1,-15} | {2,-15} | {3,-20} | {4,-15} | {5,-25} | {6,-5} | {7,-10}",
                      "ID", "Name", "Last Name", "Adress", "Telephones", "Email", "Age", "Besst Friend");
    Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------");

    foreach (var id in ids)
    {
        
        if (names.ContainsKey(id))
        {
            string isBestFriendStr = bestFriends[id] ? "Sí" : "No";

            Console.WriteLine("{0,-4} | {1,-15} | {2,-15} | {3,-20} | {4,-15} | {5,-25} | {6,-5} | {7,-10}",
                              id, names[id], lastnames[id], addresses[id], telephones[id], emails[id], ages[id], isBestFriendStr);
        }
    }
    Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------");
}

// 3. Search Contacts
static void SearchContact(List<int> ids, Dictionary<int, string> names, Dictionary<int, string> lastnames, Dictionary<int, string> addresses, Dictionary<int, string> telephones, Dictionary<int, string> emails, Dictionary<int, int> ages, Dictionary<int, bool> bestFriends)
{
    Console.WriteLine("\n--- Search Contact ---");
    Console.WriteLine("Enter the name or last name to search:");
    string searchTerm = Console.ReadLine().Trim().ToLower();

    if (string.IsNullOrEmpty(searchTerm))
    {
        Console.WriteLine("You must enter a search term.");
        return;
    }

    List<int> foundIds = new List<int>();

    foreach (var id in ids)
    {
        // Search by name or last name
        if (names[id].ToLower().Contains(searchTerm) || lastnames[id].ToLower().Contains(searchTerm))
        {
            foundIds.Add(id);
        }
    }

    if (foundIds.Count == 0)
    {
        Console.WriteLine($"No contacts were found matching '{searchTerm}'.");
    }
    else
    {
        Console.WriteLine($"\n{foundIds.Count} contact(s) were found for '{searchTerm}':");
        foreach (var id in foundIds)
        {
            DisplayContactDetails(id, names, lastnames, addresses, telephones, emails, ages, bestFriends);
        }
    }
}

// 4. Modify Contact
static void ModifyContact(List<int> ids, Dictionary<int, string> names, Dictionary<int, string> lastnames, Dictionary<int, string> addresses, Dictionary<int, string> telephones, Dictionary<int, string> emails, Dictionary<int, int> ages, Dictionary<int, bool> bestFriends)
{
    Console.WriteLine("\n--- Modify Contact ---");
    Console.WriteLine("Enter the ID of the contact you want to modify:");

    if (!int.TryParse(Console.ReadLine(), out int idToModify))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    if (!ids.Contains(idToModify))
    {
        Console.WriteLine($"Contact with ID: {idToModify} not found.");
        return;
    }

    DisplayContactDetails(idToModify, names, lastnames, addresses, telephones, emails, ages, bestFriends);

    Console.WriteLine("\nLeave the field empty if you do not want to modify it.");

    Console.Write($"Current Name ({names[idToModify]}): ");
    string newName = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(newName)) names[idToModify] = newName;

    Console.Write($"Current Last Name ({lastnames[idToModify]}): ");
    string newLastname = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(newLastname)) lastnames[idToModify] = newLastname;

    Console.Write($"Current Address ({addresses[idToModify]}): ");
    string newAddress = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(newAddress)) addresses[idToModify] = newAddress;

    Console.Write($"Current Phone ({telephones[idToModify]}): ");
    string newPhone = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(newPhone)) telephones[idToModify] = newPhone;

    Console.Write($"Current Email ({emails[idToModify]}): ");
    string newEmail = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(newEmail)) emails[idToModify] = newEmail;

    // Modify age
    Console.Write($"Current Age ({ages[idToModify]}): ");
    string newAgeStr = Console.ReadLine();
    if (int.TryParse(newAgeStr, out int newAge) && newAge > 0)
    {
        ages[idToModify] = newAge;
    }
    else if (!string.IsNullOrWhiteSpace(newAgeStr))
    {
        Console.WriteLine("⚠️ Age not modified: Invalid value.");
    }

    // Modify best friend
    string currentBestFriend = bestFriends[idToModify] ? "1. Yes" : "2. No";
    Console.Write($"Current best friend ({currentBestFriend}). Enter 1 for Yes, 2 for No, or leave empty to keep current: ");
    string newBestFriendStr = Console.ReadLine();
    if (int.TryParse(newBestFriendStr, out int newBestFriendOption))
    {
        if (newBestFriendOption == 1) bestFriends[idToModify] = true;
        else if (newBestFriendOption == 2) bestFriends[idToModify] = false;
        else Console.WriteLine("⚠️ Best friend status not modified: Invalid option.");
    }

    Console.WriteLine($"\n✅ Contact (ID: {idToModify}) modified successfully.");
}

// 5. Delete Contact
static void DeleteContact(List<int> ids, Dictionary<int, string> names, Dictionary<int, string> lastnames, Dictionary<int, string> addresses, Dictionary<int, string> telephones, Dictionary<int, string> emails, Dictionary<int, int> ages, Dictionary<int, bool> bestFriends)
{
    Console.WriteLine("\n--- Delete Contact ---");
    Console.WriteLine("Enter the ID of the contact you want to delete:");

    if (!int.TryParse(Console.ReadLine(), out int idToDelete))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    if (!ids.Contains(idToDelete))
    {
        Console.WriteLine($"Contact with ID: {idToDelete} not found.");
        return;
    }

    // Show details and confirm
    DisplayContactDetails(idToDelete, names, lastnames, addresses, telephones, emails, ages, bestFriends);

    Console.WriteLine($"\nAre you sure you want to delete {names[idToDelete]} {lastnames[idToDelete]}? (Y/N)");
    string confirmation = Console.ReadLine().Trim().ToUpper();

    if (confirmation == "Y")
    {
        // Delete from all collections
        ids.Remove(idToDelete);
        names.Remove(idToDelete);
        lastnames.Remove(idToDelete);
        addresses.Remove(idToDelete);
        telephones.Remove(idToDelete);
        emails.Remove(idToDelete);
        ages.Remove(idToDelete);
        bestFriends.Remove(idToDelete);

        Console.WriteLine($"\n✅ Contact (ID: {idToDelete}) deleted successfully.");
    }
    else
    {
        Console.WriteLine("❌ Deletion canceled.");
    }
}

// The original AddContact method is kept for option 1
static void add(List<int> ids, Dictionary<int, string> names, Dictionary<int, string> lastnames, Dictionary<int, string> addresses, Dictionary<int, string> telephones, Dictionary<int, string> emails, Dictionary<int, int> ages, Dictionary<int, bool> bestFriends)
{
    Console.WriteLine("\n--- Add New Contact ---");
    Console.WriteLine("Enter the person's first name");
    string name = Console.ReadLine();
    Console.WriteLine("Enter the person's last name");
    string lastname = Console.ReadLine();
    Console.WriteLine("Enter the address");
    string address = Console.ReadLine();
    Console.WriteLine("Enter the person's phone number");
    string phone = Console.ReadLine();
    Console.WriteLine("Enter the person's email");
    string email = Console.ReadLine();

    int age;
    Console.WriteLine("Enter the person's age (number)");
    // Basic error handling for age
    while (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
    {
        Console.WriteLine("Invalid age. Please enter a positive integer:");
    }

    int isBestFriendOption;
    Console.WriteLine("Specify if they are a best friend: 1. Yes, 2. No");
    // Basic error handling for best friend option
    while (!int.TryParse(Console.ReadLine(), out isBestFriendOption) || (isBestFriendOption != 1 && isBestFriendOption != 2))
    {
        Console.WriteLine("Invalid option. Enter 1 for Yes or 2 for No:");
    }
    bool isBestFriend = isBestFriendOption == 1;

    // Generate robust ID
    var id = ids.Count == 0 ? 1 : ids.Max() + 1;

    ids.Add(id);
    names.Add(id, name);
    lastnames.Add(id, lastname);
    addresses.Add(id, address);
    telephones.Add(id, phone);
    emails.Add(id, email);
    ages.Add(id, age);
    bestFriends.Add(id, isBestFriend);

    Console.WriteLine($"\n Contact '{name} {lastname}' (ID: {id}) added successfully.");
}