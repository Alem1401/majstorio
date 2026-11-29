namespace Majstorio.Model.Requests.Review;

public class ReviewSearchRequest : BaseSearchRequest
{
    public int? Rating { get; set; }
    public int? AppointmentId { get; set; }
}
