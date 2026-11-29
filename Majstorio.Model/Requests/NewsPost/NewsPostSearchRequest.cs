namespace Majstorio.Model.Requests.NewsPost;

public class NewsPostSearchRequest : BaseSearchRequest
{
    public string? Title { get; set; }
    public int? AuthorId { get; set; }
}
