public class Book
{
    /// <summary> Поле с авто-свойствами название книги. </summary>
    public string Title { get; set; }

    /// <summary> Поле с авто-свойствами автора книги. </summary>
    public string Author { get; set; }

    /// <summary> Поле с авто-свойствами год издания книги. </summary>
    public int Year { get; set; }

    /// <summary> Конструктор класса <see cref="Book"/>. </summary>
    /// <param name="title">Название книги.</param>
    /// <param name="author">Автор книги.</param>
    /// <param name="year">Год издания.</param>
    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }
}