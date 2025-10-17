public class Person
{
    private string name;
    private Company company;

    public Person(string name, Company company)
    {
        this.name = name;
        this.company = company;
    }

    public void Print()
    {
        Console.WriteLine($"Имя: {name}");
        company.Print();
    }
}
