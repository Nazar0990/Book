using System;
using System.Collections.Generic;
using System.Text;

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }

    public override string ToString() => $"{Title} — {Author}";
}

public class ReadingList
{
    private Book[] _books;
    private int _count;

    public int Count => _count;
    public int Capacity { get; private set; }

    public ReadingList(int capacity = 10)
    {
        Capacity = capacity;
        _books = new Book[capacity];
        _count = 0;
    }

    public Book this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException();
            return _books[index];
        }
        set
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException();
            _books[index] = value;
        }
    }

    public Book this[string title]
    {
        get
        {
            int idx = FindIndexByTitle(title);
            if (idx == -1)
                throw new ArgumentException();
            return _books[idx];
        }
        set
        {
            int idx = FindIndexByTitle(title);
            if (idx == -1)
                throw new ArgumentException();
            _books[idx] = value;
        }
    }

    public IEnumerable<Book> this[AuthorKey key]
    {
        get
        {
            for (int i = 0; i < _count; i++)
            {
                if (_books[i]?.Author.Equals(key.AuthorName, StringComparison.OrdinalIgnoreCase) == true)
                    yield return _books[i];
            }
        }
    }

    public readonly struct AuthorKey
    {
        public string AuthorName { get; }

        public AuthorKey(string authorName) => AuthorName = authorName;
    }

    private int FindIndexByTitle(string title)
    {
        for (int i = 0; i < _count; i++)
        {
            if (_books[i]?.Title.Equals(title, StringComparison.OrdinalIgnoreCase) == true)
                return i;
        }
        return -1;
    }

    private int FindIndexByAuthor(string author)
    {
        for (int i = 0; i < _count; i++)
        {
            if (_books[i]?.Author.Equals(author, StringComparison.OrdinalIgnoreCase) == true)
                return i;
        }
        return -1;
    }

    public void AddBook(Book book)
    {
        if (book == null)
            throw new ArgumentNullException(nameof(book));

        if (_count >= _books.Length)
        {
            Array.Resize(ref _books, _books.Length * 2);
            Capacity = _books.Length;
        }

        _books[_count++] = book;
    }

    public bool RemoveBook(string title)
    {
        int idx = FindIndexByTitle(title);
        return RemoveAt(idx);
    }

    public bool RemoveBookByAuthor(string author)
    {
        int idx = FindIndexByAuthor(author);
        return RemoveAt(idx);
    }

    private bool RemoveAt(int index)
    {
        if (index < 0 || index >= _count)
            return false;

        for (int i = index; i < _count - 1; i++)
            _books[i] = _books[i + 1];

        _books[--_count] = null;
        return true;
    }

    public bool ContainsBook(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return false;

        return FindIndexByTitle(title) != -1;
    }

    public bool ContainsAuthor(string author)
    {
        if (string.IsNullOrWhiteSpace(author))
            return false;

        return FindIndexByAuthor(author) != -1;
    }

    public override string ToString()
    {
        if (_count == 0)
            return "Список книг порожній.";

        string result = "Список книг до прочитання:";
        for (int i = 0; i < _count; i++)
            result += $"{i + 1}. {_books[i]}";

        return result;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        var toRead = new ReadingList(5);

        toRead.AddBook(new Book("Тіні забутих предків", "Михайло Коцюбинський"));
        toRead.AddBook(new Book("Місто", "Валер'ян Підмогильний"));
        toRead.AddBook(new Book("Мартин Боруля", "Іван Карпенко‑Карий"));
        toRead.AddBook(new Book("Енеїда", "Іван Котляревський"));
        toRead.AddBook(new Book("Земля", "Олесь Гончар"));
        toRead.AddBook(new Book("Максим Гримач", "Михайло Стельмах"));
        toRead.AddBook(new Book("Собор", "Олесь Гончар"));
        toRead.AddBook(new Book("Гайдамаки", "Тарас Шевченко"));
        toRead.AddBook(new Book("Кобзар", "Тарас Шевченко"));
        toRead.AddBook(new Book("Лісова пісня", "Лесь Мартович"));

        Console.WriteLine(toRead);
        Console.WriteLine();

        Console.WriteLine($"Книга за індексом 0: {toRead[0]}");
        Console.WriteLine($"Книга за назвою 'Собор': {toRead["Собор"]}");
        Console.WriteLine();

        var goncharBooks = toRead[new ReadingList.AuthorKey("Олесь Гончар")];
        Console.WriteLine("Книги Олеся Гончара:");
        foreach (var b in goncharBooks)
            Console.WriteLine("  " + b);

        Console.WriteLine();

        Console.WriteLine($"Є ли книги Гончара: {toRead.ContainsAuthor("Олесь Гончар")}");
        Console.WriteLine($"Є ли книга 'Собор': {toRead.ContainsBook("Собор")}");

        toRead.RemoveBook("Гайдамаки");
        Console.WriteLine("Після видалення 'Гайдамаки':");
        Console.WriteLine(toRead);

        Console.ReadLine();
    }
}