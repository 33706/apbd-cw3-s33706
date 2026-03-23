namespace APBDcw3;

public enum UserType
{
    Student,
    Employee
}

public class Person
{
    public static int idCounter = 1;
    public int ID { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string MailAddress { get; set; }
    public UserType UserType { get; set; }

    public Person(string Name, string Surname, string MailAddress, UserType UserType)
    {
        ID = idCounter++;
        Name = Name;
        Surname = Surname;
        MailAddress = MailAddress;
        UserType = UserType;
    }
}