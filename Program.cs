using System;
using System.Collections.Generic;

class Contact
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
}

class Program
{
    static List<Contact> contacts = new List<Contact>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n====== CONTACT BOOK ======");
            Console.WriteLine("1. Add Contact");
            Console.WriteLine("2. View Contacts");
            Console.WriteLine("3. Search Contact");
            Console.WriteLine("4. Delete Contact");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine())
            {
                case "1": AddContact(); break;
                case "2": ViewContacts(); break;
                case "3": SearchContact(); break;
                case "4": DeleteContact(); break;
                case "5": return;
                default: Console.WriteLine("Invalid choice. Try again."); break;
            }
        }
    }

    static void AddContact()
    {
        Contact c = new Contact();

        Console.Write("Enter Name: ");
        c.Name = Console.ReadLine();

        Console.Write("Enter Phone: ");
        c.Phone = Console.ReadLine();

        Console.Write("Enter Email: ");
        c.Email = Console.ReadLine();

        contacts.Add(c);
        Console.WriteLine("Contact added successfully!");
    }

    static void ViewContacts()
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("No contacts found.");
            return;
        }

        Console.WriteLine("\n--- Contact List ---");
        foreach (var c in contacts)
        {
            Console.WriteLine($"Name: {c.Name}, Phone: {c.Phone}, Email: {c.Email}");
        }
    }

    static void SearchContact()
    {
        Console.Write("Enter name to search: ");
        string name = Console.ReadLine().ToLower();

        foreach (var c in contacts)
        {
            if (c.Name.ToLower().Contains(name))
            {
                Console.WriteLine($"Found: {c.Name}, {c.Phone}, {c.Email}");
                return;
            }
        }

        Console.WriteLine("Contact not found.");
    }

    static void DeleteContact()
    {
        Console.Write("Enter name to delete: ");
        string name = Console.ReadLine().ToLower();

        for (int i = 0; i < contacts.Count; i++)
        {
            if (contacts[i].Name.ToLower().Contains(name))
            {
                contacts.RemoveAt(i);
                Console.WriteLine("Contact deleted successfully.");
                return;
            }
        }

        Console.WriteLine("Contact not found.");
    }
}
