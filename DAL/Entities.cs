namespace DAL;

public interface IDrawable
{
    string Draw();
}

public class Student : IDrawable
{
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public int Course { get; set; }
    public string StudentCard { get; set; } = "";
    public decimal Scholarship { get; set; }
    public string Passport { get; set; } = "";

    public string Draw() => $"Студент {LastName} {FirstName} малює картину.";
}

public class Postman : IDrawable
{
    public string Name { get; set; } = "";
    public string DeliverMail() => $"Листоноша {Name} розносить пошту.";
    public string Draw() => $"Листоноша {Name} малює схему маршруту.";
}

public class Mountaineer : IDrawable
{
    public string Name { get; set; } = "";
    public bool HasEquipment { get; set; }

    public string GoToMountains()
    {
        return HasEquipment 
            ? $"Альпініст {Name} йде в похід у гори." 
            : $"Альпініст {Name} не може піти в гори: немає спорядження.";
    }

    public string Draw() => $"Альпініст {Name} малює карту вершин.";
}