namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            Book book = new Book();
            Console.WriteLine(book.password); // as it's a private field in book class it can't be used outside it.

            #endregion
            #region Question 2
            Console.WriteLine(book.copiesInStock); // 5 - internal means field inherited from any place inside the assembly ( same call Main() )
            #endregion
            #region Question 3
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);
            #endregion
            #region Question 4
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);
            #endregion
            #region Question 5
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
            #endregion
            #region Question 6
            int genreNumber = 1;
            Genre _genre = (Genre)genreNumber;
            Console.WriteLine(_genre);
            #endregion
            #region Question 7
            Genre _genre1 = Genre.Fiction;
            string genreText = _genre1.ToString();
            Console.WriteLine(genreText);
            #endregion
            #region Question 8
            string _genreText = "Science";
            Genre _genre2 = (Genre)Enum.Parse(typeof(Genre), _genreText);
            Console.WriteLine(_genre2);
            #endregion
        }
    }
}
