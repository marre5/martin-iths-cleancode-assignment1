namespace CrmApp;

public interface IWelcomeMailer
{
    void SendWelcomeMail(Customer c);
}

public class ConsoleWelcomeMailer : IWelcomeMailer
{
    public void SendWelcomeMail(Customer c)
    {
        Console.WriteLine("Skickar mejl till " + c.Email + ": Välkommen " + c.Name);
    }
}
