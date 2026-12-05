
namespace Demo
{
    enum Genre
    {
        Fiction,
        NonFiction,
        Science 
    }
    internal class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;

        public Genre Genre { get; set; }
    }
}
