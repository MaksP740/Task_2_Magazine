namespace Task_2_Magazine;

class Program
{
    static void Main(string[] args)
    {
        Magazine magazine = new Magazine(
            "Forbes", 
            new DateTime(2026, 1, 1),
            "Бізнес-журнал про фінанси та підприємництво",
            "+380671112233",
            "info@forbes.com" );
        Console.WriteLine(magazine);
        
        
        Console.WriteLine("==== [ Хочете додати новий журнал ] ====");
        Magazine magazine_1 = new Magazine();
        magazine_1.InputUser();
        Console.WriteLine(magazine_1);
    }
}

class Magazine
{
    int id;
    string name;
    DateTime yearFoundation;
    string description;
    string phone;
    string email;
    
    public Magazine(){}
    public Magazine(string _name, DateTime _yearFoundation, string _description, string _phone, string _email)
    {
        randID();
        name = _name;
        yearFoundation = _yearFoundation;
        Description = _description;
        Phone = _phone;
        Email = _email;
    }

    public void randID()
    {
        Random rnd = new Random();
        id = rnd.Next(1000, 9999);
    }
    public int Id
    {
        get { return id; }
    }
    public string Name()
    {
        return name;
    }
    public DateTime YearFoundation()
    {
        return yearFoundation;
    }
    public string Description
    {
        get { return description; }
        set
        {
            if (value == "")
            {
                Console.WriteLine("Потрібно вказати опис!");
                return;
            }
            description = value;
        }
    }
    public string Phone
    {
        get { return phone; }
        set
        {
            if (value == "")
            {
                Console.WriteLine("Ви не вказали номер телефону!");
                return;
            }
            phone = value;
        }
    }
    public string Email
    {
        get { return email; }
        set
        {
            if (!value.Contains('@'))
            {
                Console.WriteLine("Ви не вказали Email!");
                return;
            }
            email = value;
        }
    }
    public void InputUser()
    {
        randID();
        
        Console.Write("Введіть назву журналу: ");
        name = Console.ReadLine();
        
        Console.Write("Введіть рік заснування: ");
        int year = Convert.ToInt32(Console.ReadLine());
        yearFoundation = new DateTime(year, 1, 1);
        
        Console.Write("Введіть опис журналу: ");
        description = Console.ReadLine();
        
        Console.Write("Введіть номер телефону: ");
        phone = Console.ReadLine();
        
        Console.Write("Введіть Email: ");
        email = Console.ReadLine();
    }
    public override string ToString()
    {
        return $"========== ЖУРНАЛ ==========\n" +
               $"-> ID: {id}\n" +
               $"-> Назва: {name}\n" +
               $"-> Рік заснування: {yearFoundation.Year} рік\n" +
               $"-> Опис: {description}\n" +
               $"-> Телефон: {phone}\n" +
               $"-> Email: {email}\n" +
               $"============================";
    }
}