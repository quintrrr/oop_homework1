using pi_homework1.Interface;

namespace pi_homework1.Classes;

public class Shop : IPrimary
{
    public Guid Id { get; }
    public string Name { get; set; }
    public int Key { get; set; }

    public Shop(string name, int key)
    {
        Id = Guid.NewGuid();
        Name = name;
        Key = key;
    }
    
    public Shop(Guid id, string name, int key)
    {
        Id = id;
        Name = name;
        Key = key;
    }
    
    public static List<Shop> InitShops()
    {
        return new List<Shop>()
        {
            new ("Магнит", 2001),
            new ("Пятёрочка", 2002),
            new ("Лента", 2003)
        };
    }

    public static void WriteShops(List<Shop> shops, string filePath = "shops.txt")
    {
        using (var writer = new StreamWriter(filePath, false))
        {
            foreach (var shop in shops)
            {
                writer.WriteLine($"{shop.Id}, {shop.Name}, {shop.Key}");
            }
        }
    }

    public static List<Shop> ReadShops(string filePath = "shops.txt")
    {
        var shops = new List<Shop>();
        if (!File.Exists(filePath)) return shops;

        foreach (var line in File.ReadAllLines(filePath))
        {
            if (!string.IsNullOrEmpty(line))
            {
                var parts = line.Split(',');
                shops.Add(new Shop(Guid.Parse(parts[0].Trim()), parts[1].Trim(), int.Parse(parts[2].Trim())));
            }
        }

        return shops;
    }

    public static void PrintShops(List<Shop> shops)
    {
        Console.WriteLine("Реестр магазинов:");
        for (var i = 0; i < shops.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {shops[i].Name}, {shops[i].Key}");
        }
    }
}