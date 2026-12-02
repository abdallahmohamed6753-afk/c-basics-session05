using BookLibrary;

class Program
{
    static void Main()
    {
        Book book = new Book();

        #region Q1
        // Console.WriteLine(book.password);
        // Error: password is private, so it can only be used inside the Book class.
        //     هيدي ايرور عشان الباس برايفت وما فينا نوصلله من هنا
        #endregion

        #region Q2 
        Console.WriteLine(book.copiesInStock);
        // ايرور عشانcopiesInStock  انترنال شغال في الكلاس بس ما فينا نوصلله من هون
        #endregion

        #region Q3 
        book.Title = "C# Basics";
        Console.WriteLine(book.Title);
        #endregion

        #region Q4
        book.Genre = Genre.Science;
        Console.WriteLine(book.Genre);
        #endregion

        #region Q5 
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);
        #endregion

        #region Q6
        int genreNumber = 1;
        Genre g1 = (Genre)genreNumber;
        Console.WriteLine(g1);
        #endregion

        #region Q7 
        Genre genre = Genre.Fiction;
        string s = genre.ToString();
        Console.WriteLine(s);
        #endregion

        #region Q8 
        string genreText = "Science";
        Genre g2 = (Genre)Enum.Parse(typeof(Genre), genreText);
        Console.WriteLine(g2);
        #endregion

        #region Q9 
        string text = "Mystery";
        if (Enum.TryParse(text, out Genre g3))
            Console.WriteLine(g3);
        else
            Console.WriteLine("Unknown genre");
        #endregion
    }
}
