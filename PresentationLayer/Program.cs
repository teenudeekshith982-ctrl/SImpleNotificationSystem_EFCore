using BusinessLayer;
using DataAccessLayer;
using NotificationSenders;
using Models;
namespace PresentationLayer;
public class Program
{
    public static void Main(string[] args)
    {
        // In  the ui layer we are showing the menu and giving acess to only business layer
        // so that user can choose the option and get the work done.
        
        UserService userService = new UserService();
        NotificationHistoryService notificationHistoryService = new NotificationHistoryService();
        
        while (true)
        {
            Console.WriteLine("\n------------ Menu ------------");
            Console.WriteLine("1. Add User");
            Console.WriteLine("2. Get User");
            Console.WriteLine("3. Get Users");
            Console.WriteLine("4. Delete User");
            Console.WriteLine("5. Update User");
            Console.WriteLine("6. Send Email");
            Console.WriteLine("7. Send SMS");
            Console.WriteLine("8. View Emails Sent");
            Console.WriteLine("9. View SMS Sent");
            Console.WriteLine("10. Exit");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input");
                continue;
            }

            switch (choice)
            {
                case 1:
                {
                    try
                    {
                        User user = new User();

                        Console.Write("Enter Name: ");
                        user.Name = Console.ReadLine() ?? "";

                        Console.Write("Enter Email: ");
                        user.Email = Console.ReadLine() ?? "";

                        Console.Write("Enter Phone: ");
                        user.Phone = Console.ReadLine() ?? "";

                        var result = userService.CreateUser(user);
                        Console.WriteLine(result != null ? "User Added" : "Failed");
                    }
                    catch (InvalidEmailException iue)
                    {
                        Console.WriteLine(iue.Message);
                    }
                    catch (InvalidPhoneException ipe)
                    {
                        Console.WriteLine(ipe.Message);
                    }

                    break;
                }

                case 2:
                {
                    Console.Write("Enter UserId: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    var user = userService.GetUser(id);
                    Console.WriteLine(user != null ? user.ToString() : "Not Found");
                    break;
                }

                case 3:
                {
                    var users = userService.GetUsers();

                    foreach (var u in users)
                        Console.WriteLine(u);

                    break;
                }

                case 4:
                {
                    Console.Write("Enter UserId: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    var result = userService.DeleteUser(id);
                    Console.WriteLine(result != null ? result.ToString() : "Not Found");
                    break;
                }

                case 5:
                {
                    try
                    {
                        Console.Write("Enter UserId: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        if (userService.GetUser(id) == null)
                        {
                            Console.WriteLine("User not found");
                            break;
                        }

                        User user = new User();

                        Console.Write("Enter Name: ");
                        user.Name = Console.ReadLine() ?? "";

                        Console.Write("Enter Email: ");
                        user.Email = Console.ReadLine() ?? "";

                        Console.Write("Enter Phone: ");
                        user.Phone = Console.ReadLine() ?? "";

                        var result = userService.UpdateUser(id, user);
                        Console.WriteLine(result != null ? "Updated" : "Failed");
                        break;
                    }
                    catch (InvalidEmailException iue)
                    {
                        Console.WriteLine(iue.Message);
                    }
                    catch (InvalidPhoneException ipe)
                    {
                        Console.WriteLine(ipe.Message);
                    }

                    break;
                }

                case 6:
                {
                    try
                    {
                        Console.Write("Enter Email: ");
                        string email = Console.ReadLine() ?? "";

                        var user = userService.GetByEmail(email);

                        if (user == null)
                        {
                            Console.WriteLine("User not found");
                            break;
                        }

                        Console.Write("Message: ");
                        string message = Console.ReadLine() ?? "";

                        Notification notification = new Notification
                        {
                            Message = message,
                            MessageType = "Email",
                            SentDate = DateTime.UtcNow,
                            UserId = user.UserId
                        };

                        NotificationService emailService = new NotificationService(new EmailNotificationSender());

                        emailService.Notify(user, notification);

                        Console.WriteLine("Email Sent");
                    }
                    catch (InvalidMessageException ime)
                    {
                        Console.WriteLine(ime.Message);
                    }
                    catch (InvalidEmailException iue)
                    {
                        Console.WriteLine(iue.Message);
                    }

                    break;
                }

                case 7:
                {
                    try
                    {
                        Console.Write("Enter Phone: ");
                        string phone = Console.ReadLine() ?? "";

                        var user = userService.GetByPhone(phone);

                        if (user == null)
                        {
                            Console.WriteLine("User not found");
                            break;
                        }

                        Console.Write("Message: ");
                        string message = Console.ReadLine() ?? "";

                        Notification notification = new Notification
                        {
                            Message = message,
                            MessageType = "Sms",
                            SentDate = DateTime.UtcNow,
                            UserId = user.UserId
                        };

                        NotificationService smsService =
                            new NotificationService(new SmsNotificationSender());

                        smsService.Notify(user, notification);

                        Console.WriteLine("SMS Sent");
                        break;
                    }
                    catch (InvalidMessageException ime)
                    {
                        Console.WriteLine(ime.Message);
                    }
                    catch (InvalidEmailException iue)
                    {
                        Console.WriteLine(iue.Message);
                    }

                    break;
                }

                case 8:
                {
                    notificationHistoryService.GetEmailNotifications();
                    break;
                }

                case 9:
                {
                    notificationHistoryService.GetSmsNotifications();
                    break;
                }
                case 10:
                {
                    return;
                }

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
}