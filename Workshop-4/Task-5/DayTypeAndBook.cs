namespace WorkshopTask5
{
    // Enum for DayType
    public enum DayType
    {
        Weekday,
        Weekend
    }

    // Record for Book
    public record Book(string Title, string Author, double Price);
}
