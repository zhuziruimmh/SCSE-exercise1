using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public class LibraryManager
    {
        private readonly List<LibraryItem> catalog;
        private readonly List<Member> members;

        public LibraryManager()
        {
            catalog = new List<LibraryItem>();
            members = new List<Member>();
        }

        public void AddItem(LibraryItem item)
        {
            catalog.Add(item);
        }

        public void RegisterMember(Member member)
        {
            members.Add(member);
        }

        public void ShowCatalog()
        {
            if (catalog.Count == 0)
            {
                Console.WriteLine("Catalog is empty.");
                return;
            }

            foreach (var item in catalog)
                Console.WriteLine(item.GetDetails());
        }

        public LibraryItem FindItemById(int id)
        {
            return catalog.Find(i => i.Id == id);
        }

        public Member FindMemberByName(string name)
        {
            return members.Find(m => m.Name == name);
        }
    }
}