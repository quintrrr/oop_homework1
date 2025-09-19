using pi_homework1.Interface;

namespace pi_homework1.Classes;

public class Good : IPrimary
{
    public Guid Id { get; }
    public string Name { get; set; }
    public int Key { get; set; }

    public Good(string name, int key)
    {
        Id = Guid.NewGuid();
        Name = name;
        Key = key;
    }
    
    public Good(Guid id, string name, int key)
    {
        Id = id;
        Name = name;
        Key = key;
    }

    public decimal GetPrice()
    {
        return 0;
    }
    
    public static List<Good> InitGoods()
    {
        return new List<Good>()
        {
            new ("Хлеб", 1001),
            new ("Молоко", 1002),
            new ("Сахар", 1003),
            new ("Соль", 1004),
            new ("Чай", 1005),
            new ("Кофе", 1006),
            new ("Яйца", 1007),
            new ("Масло сливочное", 1008),
            new ("Мука", 1009),
            new ("Макароны", 1010),
            new ("Рис", 1011),
            new ("Гречка", 1012),
            new ("Колбаса", 1013),
            new ("Сыр", 1014),
            new ("Йогурт", 1015),
            new ("Печенье", 1016),
            new ("Шоколад", 1017),
            new ("Минеральная вода", 1018),
            new ("Сок яблочный", 1019),
            new ("Пельмени", 1020)
        };
    }

    public static void WriteGoods(List<Good> goods, string filePath = "goods.txt")
    {
        using (var writer = new StreamWriter(filePath, false))
        {
            foreach (var good in goods)
            {
                writer.WriteLine($"{good.Id}, {good.Name}, {good.Key}");
            }
        }
    }

    public static List<Good> ReadGoods(string filePath = "goods.txt")
    {
        var goods = new List<Good>();
        if (!File.Exists(filePath)) return goods;

        foreach (var line in File.ReadAllLines(filePath))
        {
            if (!string.IsNullOrEmpty(line))
            {
                var parts = line.Split(',');
                goods.Add(new Good(Guid.Parse(parts[0].Trim()), parts[1].Trim(), int.Parse(parts[2].Trim())));
            }
        }

        return goods;
    }

    public static void PrintGoods(List<Good> goods)
    {
        Console.WriteLine("Реестр товаров:");
        for (var i = 0; i < goods.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {goods[i].Name}, {goods[i].Key}");
        }
    }
}