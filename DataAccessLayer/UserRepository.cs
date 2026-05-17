using Npgsql;
using Models;

namespace DataAccessLayer;

public class UserRepository
{
    // CREATE USER
    public User Create(User user)
    {
        using var context = new NotificationDbContext();

        context.Users.Add(user);

        context.SaveChanges();

        return user;
    }

    // GET USER BY ID
    public User? GetUser(int id)
    {
        using var context = new NotificationDbContext();

        return context.Users
            .FirstOrDefault(u => u.UserId == id);
    }

    // GET ALL USERS
    public List<User> GetUsers()
    {
       using var context = new NotificationDbContext();
       return context.Users.ToList();
    }

    // DELETE USER
    public User? Delete(int id)
    {
        using var context = new NotificationDbContext();

        var user = context.Users
            .FirstOrDefault(u => u.UserId == id);

        if (user == null)
            return null;

        context.Users.Remove(user);

        context.SaveChanges();

        return user;
    }

    // UPDATE USER
    public User? Update(int id, User updatedUser)
    {
        using var context = new NotificationDbContext();

        var user = context.Users
            .FirstOrDefault(u => u.UserId == id);

        if (user == null)
            return null;

        user.Name = updatedUser.Name;
        user.Email = updatedUser.Email;
        user.Phone = updatedUser.Phone;

        context.SaveChanges();

        return user;
    }

    // GET BY EMAIL
    public User? GetUserByEmail(string email)
    {
        using var context = new NotificationDbContext();
        return context.Users
            .FirstOrDefault(u => u.Email == email);
    }

    // GET BY PHONE
    public User? GetUserByPhone(string phone)
    {

        using var context = new NotificationDbContext();
        return context.Users
            .FirstOrDefault(u => u.Phone == phone);
    }
}