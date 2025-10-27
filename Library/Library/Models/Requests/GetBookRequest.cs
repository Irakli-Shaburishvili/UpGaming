namespace Library.Models.Requests
{
    public class GetBookRequest
    {
        public int? PublicationYear { get; set; }
        public string? SortBy { get; set; }
    }
}
