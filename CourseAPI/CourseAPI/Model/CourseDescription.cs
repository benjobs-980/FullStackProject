namespace CourseAPI.Model
{
    public class CourseDescription
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? ShortDescription { get; set; }
        public decimal Price { get; set; }
        public int DurationInHours { get; set; }
        public string? Slug { get; set; }
    }
}
