using pi_homework1.Interface;

namespace pi_homework1.Classes;

public class Client : IPrimary
{
    public Guid Id { get; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Patronymic { get; set; }
    public DateTime DateOfBirth { get; set; }
    public int Age {
        get
        {
            if (DateTime.Now.Month > DateOfBirth.Month ||
                DateTime.Now.Month == DateOfBirth.Month && DateTime.Now.Day >= DateOfBirth.Day)
            {
                return DateTime.Now.Year - DateOfBirth.Year;
            }
            return DateTime.Now.Year - DateOfBirth.Year - 1;
        }
    }

    public Client(string firstName, string lastName, string patronymic, DateTime dateOfBirth)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Patronymic = patronymic;
        DateOfBirth = dateOfBirth;
    }
    
    public Client(Guid id, string firstName, string lastName, string patronymic, DateTime dateOfBirth)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Patronymic = patronymic;
        DateOfBirth = dateOfBirth;
    }

    public bool IsAdult()
    {
        return Age >= 18;
    }
    
    public static List<Client> InitClients()
    {
        return new List<Client>()
        {
            new ("Иван", "Иванов", "Иванович", new DateTime(2000, 2, 1)),
            new ("Петр", "Петров", "Петрович", new DateTime(2005, 5, 15)),
            new ("Мария", "Сидорова", "Алексеевна", new DateTime(1995, 10, 10)),
            new ("Анна", "Кузнецова", "Викторовна", new DateTime(1988, 7, 22)),
            new ("Дмитрий", "Смирнов", "Николаевич", new DateTime(2010, 1, 30))
        };
    }
    
    public static void WriteClients(List<Client> clients, string filePath = "clients.txt")
    {
        using (var writer = new StreamWriter(filePath, false))
        {
            foreach (var client in clients)
            {
                writer.WriteLine($"{client.Id}, {client.FirstName}," +
                                 $" {client.LastName}, {client.Patronymic}, {client.DateOfBirth}");
            }
        }
    }
    
    public static List<Client> ReadClients(string filePath = "clients.txt")
    {
        var clients = new List<Client>();
        if (!File.Exists(filePath)) return clients;

        foreach (var line in File.ReadAllLines(filePath))
        {
            if (!string.IsNullOrEmpty(line))
            {
                var parts = line.Split(',');
                clients.Add(new Client(Guid.Parse(parts[0].Trim()),
                    parts[1].Trim(), parts[2].Trim(), 
                    parts[3].Trim(),DateTime.Parse(parts[4].Trim())));
            }
        }

        return clients;
    }
    
    public static void PrintClients(List<Client> clients)
    {
        Console.WriteLine("Реестр клиентов:");
        for (var i = 0; i < clients.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {clients[i].FirstName} {clients[i].LastName}" +
                              $" {clients[i].Patronymic}, {clients[i].DateOfBirth.ToShortDateString()}");
        }
    }
}