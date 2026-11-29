namespace Majstorio.Model.Requests.Notification;

public class NotificationSearchRequest : BaseSearchRequest
{
    public bool? IsRead { get; set; }
}
