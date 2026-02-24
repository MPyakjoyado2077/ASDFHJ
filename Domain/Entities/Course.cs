using System.Data.Common;

public class Course
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public decimal Price { get; set; }
    public int DurationWeeks { get; set; }
}
