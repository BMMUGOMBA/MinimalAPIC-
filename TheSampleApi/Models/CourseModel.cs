namespace TheSampleApi.Models;

public class CourseModel
{
    public int Id { get; set; }
    public bool IsPreorder { get; set; }
    public required string CourseUrl { get; set; } = string.Empty;
    public required string CourseType { get; set; } = string.Empty;
    public required string CourseName { get; set; } = string.Empty;
    public int CourseLessonCount { get; set; }
    public double CourseLengthInHours { get; set; }
    public required string ShortDescription { get; set; } = string.Empty;
    public required string CourseImage { get; set; } = string.Empty;
    public decimal PriceInUSD { get; set; }
    public required string CoursePreviewLink { get; set; } = string.Empty;
}

