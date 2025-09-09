namespace LibrarySystem
{
    public class TextBook : LibraryItem
    {
        private readonly string publisher;

        public string Publisher { get { return publisher; } }

        public TextBook(int id, string title, string publisher)
            : base(id, title, ItemType.TextBook)
        {
            this.publisher = publisher;
        }

        public override string GetDetails()
        {
            return "Title: " + Title + ", Publisher: " + publisher;
        }
    }
}