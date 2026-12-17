var movie1 = new Movie();
var movie2 = new Movie("Oppenheimer");
var movie3 = new Movie("The Matrix", "Sci-fi", 9);

movie1.PrintInfo();
movie2.PrintInfo();
movie3.PrintInfo();

public class Movie
{
    public string Title { get; }
    public string Genre { get; }
    public int Rating { get; }

    public Movie() : this("Без названия", "Неизвестен", 0)
    {
    }

    public Movie(string title) : this(title, "Неизвестен", 0)
    {
    }

    public Movie(string title, string genre, int rating)
    {
        Title = title;
        Genre = genre;
        Rating = rating;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Название: {Title}, жанр: {Genre}, рейтинг: {Rating}.");
    }
}