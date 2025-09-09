namespace LibrarySystem
{
    public class Novel : LibraryItem
    {
        private readonly string author;

        public string Author { get { return author; } }

        public Novel(int id, string title, string author)
            : base(id, title, ItemType.Novel)
        {
            this.author = author;
        }

        public override string GetDetails()
        {
            return "Title: " + Title + ", Author: " + Author;
        }
    }
}