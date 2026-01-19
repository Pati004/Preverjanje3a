namespace Core.Models;

public class Student
{
    public string Vpisna { get; set; } = "";
    public string Ime { get; set; } = "";
    public string Priimek { get; set; } = "";
    public List<Predmet> Predmeti { get; set; } = new();
}