using Core.Models;

namespace Core.Data;

public static class InMemoryData
{
    public static List<Student> Students { get; } = new()
    {
        new Student
        {
            Vpisna = "63123456", Ime="Ana", Priimek="Novak",
            Predmeti = new()
            {
                new Predmet{ SifraPredmeta="RIS", NazivPredmeta="Razvoj IS", Kreditne=6, Ocena=9 },
                new Predmet{ SifraPredmeta="WEB", NazivPredmeta="Spletne tehnologije", Kreditne=6, Ocena=8 }
            }
        },
        new Student
        {
            Vpisna = "63111111", Ime="Miha", Priimek="Kranjc",
            Predmeti = new() // kritičen: brez predmetov
        }
    };
}