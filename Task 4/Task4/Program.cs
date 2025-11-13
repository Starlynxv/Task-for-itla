
using System;
using System.Collections.Generic;
using System.Linq;


public class Contact
{
    // Properties
    public int Id { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }

    // Constructor
    public Contact(int id, string name, string phone, string email, string address)
    {
        Id = id;
        Name = name;
        Phone = phone;
        Email = email;
        Address = address;
    }

    // Object behavior
    public void DisplayDetails()
    {
        Console.WriteLine($"{Id,-10}{Name,-15}{Phone,-15}{Email,-20}{Address}");
    }
}


public class ContactManager
{
    
    private List<Contact> _contacts = new List<Contact>();
    private int _nextId = 1; 

  
    private Contact FindContactById(int id)
    {
        return _contacts.FirstOrDefault(c => c.Id == id);
    }

    // 1. Add Contact
    public void AddContact()
    {
        Console.WriteLine("Let's add that contact that drives you crazy.");

        Console.Write("Enter Name: ");
        var name = Console.ReadLine();

        Console.Write("Enter Phone: ");
        var phone = Console.ReadLine();

        Console.Write("Enter Email: ");
        var email = Console.ReadLine();

        Console.Write("Enter Address: ");
        var address = Console.ReadLine();

      
        Contact newContact = new Contact(_nextId, name, phone, email, address);
        _contacts.Add(newContact);
        _nextId++;
        Console.WriteLine("\nContact added successfully!");
    }

    // 2. View Contacts
    public void ViewContacts()
    {
        if (!_contacts.Any())
        {
            Console.WriteLine("There are no contacts in the agenda.");
            return;
        }

        Console.WriteLine("Id        Name           Phone          Email               Address");
        Console.WriteLine("________________________________________________________________________________");

        foreach (var contact in _contacts)
        {
            contact.DisplayDetails(); 
        }
        Console.WriteLine("________________________________________________________________________________");
    }

    // 3. Edit Contact
    public void EditContact()
    {
        ViewContacts();
        Console.Write("Enter the Contact Id to Edit: ");
        if (!int.TryParse(Console.ReadLine(), out int selectedId)) return;

        Contact contactToEdit = FindContactById(selectedId);

        if (contactToEdit == null)
        {
            Console.WriteLine("ID not found.");
            return;
        }

        Console.WriteLine($"Editing: {contactToEdit.Name}");

        // Modify the Contact object's properties directly
        Console.Write($"The current name is: {contactToEdit.Name}, Enter the New Name (or press Enter to keep): ");
        var newName = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newName)) contactToEdit.Name = newName;

        Console.Write($"The current Phone is: {contactToEdit.Phone}, Enter the New Phone (or press Enter to keep): ");
        var newPhone = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newPhone)) contactToEdit.Phone = newPhone;

        Console.Write($"The current Email is: {contactToEdit.Email}, Enter the New Email (or press Enter to keep): ");
        var newEmail = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newEmail)) contactToEdit.Email = newEmail;

        Console.Write($"The current Address is: {contactToEdit.Address}, Enter the New Address (or press Enter to keep): ");
        var newAddress = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newAddress)) contactToEdit.Address = newAddress;

        Console.WriteLine("\nContact modified successfully.");
    }

    // 4. Delete Contact
    public void DeleteContact()
    {
        ViewContacts();
        Console.Write("Enter a Contact Id to Delete: ");
        if (!int.TryParse(Console.ReadLine(), out int selectedId)) return;

        Contact contactToDelete = FindContactById(selectedId);

        if (contactToDelete == null)
        {
            Console.WriteLine("ID not found.");
            return;
        }

        Console.WriteLine($"Are you sure you want to delete {contactToDelete.Name}? 1. Yes, 2. No");
        if (Console.ReadLine() == "1")
        {
            _contacts.Remove(contactToDelete);
            Console.WriteLine("Contact deleted successfully.");
        }
    }

    // 5. Search Contact
    public void SearchContact()
    {
        Console.Write("Enter a Contact Id to Display: ");
        if (!int.TryParse(Console.ReadLine(), out int selectedId)) return;

        Contact contactFound = FindContactById(selectedId);

        if (contactFound == null)
        {
            Console.WriteLine("ID not found.");
            return;
        }

        Console.WriteLine("--- Contact Details ---");
        Console.WriteLine($"ID: {contactFound.Id}");
        Console.WriteLine($"Name: {contactFound.Name}");
        Console.WriteLine($"Phone: {contactFound.Phone}");
        Console.WriteLine($"Email: {contactFound.Email}");
        Console.WriteLine($"Address: {contactFound.Address}");
        Console.WriteLine("-----------------------");
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("My Crazy Agenda");
        Console.WriteLine("Welcome to your contacts list");

        
        ContactManager manager = new ContactManager();

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.Write("1. Add Contact      ");
            Console.Write("2. View Contacts      ");
            Console.Write("3. Search Contacts      ");
            Console.Write("4. Modify Contact        ");
            Console.Write("5. Delete Contact      ");
            Console.WriteLine("6. Exit");
            Console.Write("Choose an option: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        manager.AddContact();
                        break;
                    case 2:
                        manager.ViewContacts();
                        break;
                    case 4:
                        manager.EditContact();
                        break;
                    case 5:
                        manager.DeleteContact();
                        break;
                    case 3:
                        manager.SearchContact();
                        break;
                    case 6:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid Option");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number.");
            }
        }
    }
}