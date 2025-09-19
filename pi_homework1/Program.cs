using pi_homework1.Classes;

class Program
{
    public static void Main()
    {
        var goods = Good.InitGoods();
        Good.WriteGoods(goods);
        var newGoods = Good.ReadGoods();
        Good.PrintGoods(newGoods);
        Console.WriteLine();
        
        var clients = Client.InitClients();
        Client.WriteClients(clients);
        var newClients = Client.ReadClients();
        Client.PrintClients(newClients);
        Console.WriteLine();
        
        var shops = Shop.InitShops();
        Shop.WriteShops(shops);
        var newShops = Shop.ReadShops();
        Shop.PrintShops(newShops);
        
        newGoods.AddRange(new List<Good>
        {
            new ("Сметана", 1021),
            new ("Кетчуп", 1022),
            new ("Майонез", 1023),
            new ("Мороженое", 1024),
            new ("Кукуруза консервированная", 1025),
            new ("Горошек консервированный", 1026),
            new ("Чипсы", 1027),
            new ("Курица", 1028),
            new ("Свинина", 1029),
            new ("Говядина", 1030)
        });
        Good.WriteGoods(newGoods);

        
        newClients.AddRange(new List<Client>
        {
            new ("Олег", "Миронов", "Степанович", new DateTime(2003, 3, 14)),
            new ("Елена", "Козлова", "Игоревна", new DateTime(1999, 11, 5)),
            new ("Александр", "Воробьёв", "Валерьевич", new DateTime(2007, 6, 29))
        });
        Client.WriteClients(newClients);
        
        newShops.AddRange(new List<Shop>
        {
            new Shop("Чижик", 2004),
            new Shop("Перекресток", 2005)
        });
        Shop.WriteShops(newShops);
    }

}