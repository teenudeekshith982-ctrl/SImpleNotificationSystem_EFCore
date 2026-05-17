namespace Models;

// user model
public class User
{
    public int UserId { get; set; }
    public  string Name { get; set; } = string.Empty;
    public  string Email { get; set; }  = string.Empty;
    public  string Phone { get; set; }  = string.Empty;

    public List<Notification> Notifications { get; set; } = new();
    public override string ToString()
    {
        return $"UserId: {UserId}\nName: {Name}\n Email: {Email}\n Phone: {Phone}";
    }
}