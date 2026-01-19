using Core.Models;
using Core.Porocila;

namespace Core.Services;

public class ReportFactory
{
    public StudentsWithoutSubjectsReport BuildStudentsWithoutSubjects(List<Student> students)
    {
        // TODO: poišči študente, ki nimajo predmetov in pripravi podatke za poročilo
        throw new NotImplementedException();
    }

    public TopStudentsReport BuildTopStudents(List<Student> students, int topN)
    {
        // TODO: poišči top N študentov in pripravi podatke za poročilo
        throw new NotImplementedException();
    }

    public PredmetiStatsReport BuildSubjectStats(List<Student> students)
    {
        // TODO: statistika predmetov: ime, število vpisov, povprečna ocena ter totalECTS
        throw new NotImplementedException();
    }

    public StudentsAboveAverageReport BuildStudentsAboveAverage(List<Student> students, double threshold)
    {
        // TODO: poišči študente, ki imajo povprečno oceno nad neke meje (threshold)
        throw new NotImplementedException();
    }

    // -------------------------
    // Helper rules / validation
    // -------------------------

    private static bool IsValidGradeOnly(Predmet v)
        => v.Ocena >= 1 && v.Ocena <= 10;

    private static bool IsValidGradedEnrollment(Predmet v)
        => !string.IsNullOrWhiteSpace(v.SifraPredmeta) && IsValidGradeOnly(v);

    private static bool IsValidEnrollmentForSubjectStats(Predmet v)
        => !string.IsNullOrWhiteSpace(v.SifraPredmeta);
}
