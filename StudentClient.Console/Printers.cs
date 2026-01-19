using Core.Models;
using Core.Porocila;

namespace StudentClient.ConsoleApp;

public static class Printers
{
    public static void PrintStudents(IEnumerable<Student> students)
    {
        var list = students.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Ni podatkov.");
            return;
        }

        foreach (var s in list)
        {
            Console.WriteLine($"- {s.Vpisna} | {s.Ime} {s.Priimek} | vpisi: {s.Predmeti?.Count ?? 0}");
        }
    }

    public static void PrintStudent(Student? s)
    {
        if (s is null)
        {
            Console.WriteLine("Študent ne obstaja.");
            return;
        }

        Console.WriteLine($"{s.Vpisna} | {s.Ime} {s.Priimek}");
        Console.WriteLine($"Vpisi: {s.Predmeti?.Count ?? 0}");
    }

    public static void PrintSubjects(IEnumerable<Predmet> vpisi)
    {
        var list = vpisi.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("Študent nima vpisanih predmetov.");
            return;
        }

        foreach (var v in list)
        {
            Console.WriteLine($"- {v.SifraPredmeta} | {v.NazivPredmeta} | ECTS: {v.Kreditne} | ocena: {v.Ocena}");
        }
    }

    public static void PrintReport(StudentsWithoutSubjectsReport r)
    {
       /* Console.WriteLine($"Report: StudentsWithoutSubjects (generatedAt={r.GeneratedAt})");
        Console.WriteLine($"Count: {r.Students.Count}");
        foreach (var s in r.Students)
            Console.WriteLine($"- {s.Vpisna} | {s.Ime} {s.Priimek}");*/
    }

    public static void PrintReport(TopStudentsReport r)
    {
        /*Console.WriteLine($"Report: TopStudents (count={r.Count}, generatedAt={r.GeneratedAt})");
        foreach (var s in r.Students)
            Console.WriteLine($"{s.Rank}. {s.Vpisna} | {s.Ime} {s.Priimek} | avg={s.PovprecnaOcena:F2} | ects={s.TotalEcts}");
            */
    }

    public static void PrintReport(PredmetiStatsReport r)
    {
        /*Console.WriteLine($"Report: SubjectStats (generatedAt={r.GeneratedAt})");
        foreach (var p in r.Predmeti)
            Console.WriteLine($"- {p.SifraPredmeta} | {p.NazivPredmeta} | enrolled={p.StVpisov} | avg={p.PovprecnaOcena:F2} | ectsTotal={p.TotalEcts}");
            */
    }

    public static void PrintReport(StudentsAboveAverageReport r)
    {
        /*Console.WriteLine($"Report: StudentsAboveAverage (threshold={r.Threshold}, generatedAt={r.GeneratedAt})");
        Console.WriteLine($"Count: {r.Students.Count}");
        foreach (var s in r.Students)
            Console.WriteLine($"- {s.Vpisna} | {s.Ime} {s.Priimek} | avg={s.PovprecnaOcena:F2}");
            */
    }
}
