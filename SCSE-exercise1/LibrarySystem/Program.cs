using System;
using System.Collections.Generic;
using LibrarySystem;

class Program
{
    static void Main()
    {
        LibraryManager library = new LibraryManager();

        library.AddItem(new Novel(1, "The Great Gatsby", "F. Scott Fitzgerald"));
        library.AddItem(new Magazine(2, "National Geographic", 202509));
        library.AddItem(new TextBook(3, "Introduction to Algorithms", "MIT Press"));

        Member alice = new Member("Alice");
        Member bob = new Member("Bob");
        library.RegisterMember(alice);
        library.RegisterMember(bob);

        Console.WriteLine("=== Library Catalog ===");
        library.ShowCatalog();

        BorrowAndPrint(alice, library.FindItemById(1));
        BorrowAndPrint(alice, library.FindItemById(2));
        BorrowAndPrint(alice, library.FindItemById(3));

        Novel newNovel = new Novel(4, "1984", "George Orwell");
        Console.WriteLine(BorrowAndPrint(alice, newNovel));
    }

    static string BorrowAndPrint(Member m, LibraryItem item)
    {
        if (item == null) return "Item not found.";
        string msg = m.BorrowItem(item);
        Console.WriteLine("[" + m.Name + "] " + msg);
        return msg;
    }
}