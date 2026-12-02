namespace BookLibrary
{
    public enum Genre { Fiction, NonFiction, Science }

    public class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
        public Genre Genre { get; set; }
    }
}
