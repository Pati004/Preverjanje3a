namespace StudentClient.ConsoleApp;

public static class OutputPaths
{
    public static string BaseDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"../../.."));
    public static string OutputDir { get; } =
        Path.Combine(BaseDir, "Output");

    public static string DomAktivniPath => Path.Combine(OutputDir, "studenti_aktivni.xml");
    public static string DomKriticniPath => Path.Combine(OutputDir, "studenti_kriticni.xml");

    public static string ReportNoSubjectsPath => Path.Combine(OutputDir, "report_students_without_subjects.xml");
    public static string ReportTopStudentsPath => Path.Combine(OutputDir, "report_top_students.xml");
    public static string ReportSubjectStatsPath => Path.Combine(OutputDir, "report_subject_stats.xml");
    public static string ReportAboveAvgPath => Path.Combine(OutputDir, "report_students_above_average.xml");

    public static void EnsureOutputDir()
    {
        Console.WriteLine(OutputDir);
        Directory.CreateDirectory(OutputDir);
    }
}
