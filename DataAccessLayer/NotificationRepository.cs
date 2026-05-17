using Models;
namespace DataAccessLayer;

// Repository for Messages table
public class NotificationRepository
{
    // SAVE MESSAGE
    public void SaveNotification(Notification notification)
    {
        using var context =  new NotificationDbContext();

        context.Messages.Add(notification);
        context.SaveChanges();
        
    }

    // GET ALL MESSAGES
    public List<Notification> GetNotifications()
    {
        using var context = new NotificationDbContext();
        return context.Messages.ToList();
    }
}