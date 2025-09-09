using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public class Member
    {
        private readonly string name;
        private readonly List<LibraryItem> borrowedItems;

        public string Name { get { return name; } }

        public Member(string name)
        {
            this.name = name;
            borrowedItems = new List<LibraryItem>();
        }

        public string BorrowItem(LibraryItem item)
        {
            if (borrowedItems.Count >= 3)
                return "You cannot borrow more than 3 items.";

            borrowedItems.Add(item);
            return item.Title + " has been added to your borrowed list.";
        }

        public string ReturnItem(LibraryItem item)
        {
            if (borrowedItems.Contains(item))
            {
                borrowedItems.Remove(item);
                return item.Title + " has been successfully returned.";
            }
            return "This item was not in your borrowed list.";
        }

        public List<LibraryItem> GetBorrowedItems()
        {
            return borrowedItems;
        }
    }
}