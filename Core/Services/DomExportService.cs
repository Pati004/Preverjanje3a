using System.Xml;
using Core.Models;

namespace Core.Services;

public class DomExportService
{
    // Prag za "kritičen" status (lahko je tudi min #kreditov, itd.)
    public double KriticnoPovprecje { get; set; } = 6.0;

    public void ExportToTwoXmlDocuments(List<Student> students, string aktivniPath, string kriticniPath)
    {
        if (students == null) throw new ArgumentNullException(nameof(students));

        var aktivni = new List<Student>();
        var kriticni = new List<Student>();

        // TODO: razdeli študente na aktivne/kritične
        // TODO: ustvari 2 XmlDocument in shrani na disk

        var docAktivni = BuildDocument(aktivni, "aktivni");
        var docKriticni = BuildDocument(kriticni, "kriticni");

        Directory.CreateDirectory(Path.GetDirectoryName(aktivniPath)!);
        Directory.CreateDirectory(Path.GetDirectoryName(kriticniPath)!);

        docAktivni.Save(aktivniPath);
        docKriticni.Save(kriticniPath);

        throw new NotImplementedException();
    }

    public (int aktivniCount, int kriticniCount, int totalVpisiAktivni, double avgOcenaAktivni)
        ReadAndComputeStats(string aktivniPath, string kriticniPath)
    {
        var docAktivni = new XmlDocument();
        docAktivni.Load(aktivniPath);

        var docKriticni = new XmlDocument();
        docKriticni.Load(kriticniPath);
        
        // TODO: naloži oba dokumenta prek DOM (XmlDocument), preštej študente
        // TODO: izračunaj vsaj 2 statistiki (npr. total vpisi v aktivnih, povp. ocena aktivnih)
        
        //return (aktivniCount, kriticniCount, totalVpisiAktivni, avgOcenaAktivni);

        throw new NotImplementedException();
    }

    private XmlDocument BuildDocument(List<Student> students, string tip)
    {
        // TODO: ustvarjanje dokumenta XML
        // za oba dokumenta je enaka XML struktura, le drugačni podatki

        throw new NotImplementedException();
    }

    // ----------------- Helperji -----------------

    private (double avg, int count) ComputeAverageGrade(Student s)
    {
        var vpisi = (s.Predmeti ?? new List<Predmet>())
            .Where(v => v.Ocena >= 1 && v.Ocena <= 10)
            .ToList();

        if (vpisi.Count == 0)
            return (0.0, 0);

        var avg = vpisi.Average(v => v.Ocena);
        return (avg, vpisi.Count);
    }
}