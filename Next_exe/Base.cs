public class Company
{
    private string title;

    public Company(string title) => this.title = title;

    public void Print() => Console.WriteLine($"Компания: {title}");
}
