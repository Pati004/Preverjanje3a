using System.Xml.Serialization;
using Core.Models;
using Core.Porocila;
using Core.Services;

namespace StudentClient.ConsoleApp;

public class AppMenu
{
    private readonly ApiClient _api;
    private readonly DomExportService _dom = new();
    private readonly ReportFactory _factory = new();
    private readonly SerializationService _serialization = new();

    // Cache – da REST ne kličemo vsakič znova
    private List<Student>? _studentsCache;

    public AppMenu(ApiClient api)
    {
        _api = api;
        OutputPaths.EnsureOutputDir();
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine("\n=== Preverjanje 3 (Client-centric) ===");
            Console.WriteLine("1 - Naloži vse študente iz REST (cache)");
            Console.WriteLine("2 - Prikaži vse študente (iz cache)");
            Console.WriteLine("3 - Pridobi študenta po vpisni (REST)");
            Console.WriteLine("4 - Pridobi predmete študenta (REST)");
            Console.WriteLine("5 - DOM: export aktivni/kritični + statistika (Output/)");
            Console.WriteLine("6 - Reporti: generiraj 4 reporte + SERIALIZIRAJ v Output/");
            Console.WriteLine("7 - Reporti: DESERIALIZIRAJ 4 reporte iz Output/ + izpis");
            Console.WriteLine("0 - Izhod");
            Console.Write("> ");

            var choice = (Console.ReadLine() ?? "").Trim();

            try
            {
                switch (choice)
                {
                    case "0":
                        return;

                    case "1":
                        await LoadStudentsToCache();
                        break;

                    case "2":
                        ShowCachedStudents();
                        break;

                    case "3":
                        await ShowStudentById();
                        break;

                    case "4":
                        await ShowSubjects();
                        break;

                    case "5":
                        await RunDomExport();
                        break;

                    case "6":
                        await GenerateAndSerializeReports();
                        break;

                    case "7":
                        DeserializeAndPrintReports();
                        break;

                    default:
                        Console.WriteLine("Neveljavna izbira.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[NAPAKA] {ex.Message}");
            }
        }
    }

    // -----------------------------------------------------
    // 1) LOAD + CACHE
    // -----------------------------------------------------
    private async Task LoadStudentsToCache()
    {
        Console.WriteLine("Pridobivam študente prek REST (XML) ...");
        _studentsCache = await _api.GetAllStudentsAsync();
        Console.WriteLine($"Naloženo: {_studentsCache.Count} študentov.");
    }

    private void EnsureCache()
    {
        if (_studentsCache is null)
            throw new InvalidOperationException("Najprej izberi opcijo 1 (naloži študente v cache).");
    }

    // -----------------------------------------------------
    // 2) DISPLAY cached students
    // -----------------------------------------------------
    private void ShowCachedStudents()
    {
        EnsureCache();
        Printers.PrintStudents(_studentsCache!);
    }

    // -----------------------------------------------------
    // 3) GET student by id (REST)
    // -----------------------------------------------------
    private async Task ShowStudentById()
    {
        var vpisna = Ask("Vpisna");
        var student = await _api.GetStudentAsync(vpisna);
        Printers.PrintStudent(student);
    }

    // -----------------------------------------------------
    // 4) GET subjects (REST)
    // -----------------------------------------------------
    private async Task ShowSubjects()
    {
        var vpisna = Ask("Vpisna");
        var subjects = await _api.GetSubjectsAsync(vpisna);
        Printers.PrintSubjects(subjects);
    }

    // -----------------------------------------------------
    // 5) DOM export + stats
    // -----------------------------------------------------
    private async Task RunDomExport()
    {
        // Cache je obvezna, da DOM dela lokalno nad enotnim naborom podatkov
        EnsureCache();

        Console.WriteLine("DOM export: ustvarjam 2 XML dokumenta (aktivni/kritični) ...");

        _dom.ExportToTwoXmlDocuments(
            _studentsCache!,
            OutputPaths.DomAktivniPath,
            OutputPaths.DomKriticniPath
        );

        Console.WriteLine("DOM dokumenta ustvarjena:");
        Console.WriteLine($"- {OutputPaths.DomAktivniPath}");
        Console.WriteLine($"- {OutputPaths.DomKriticniPath}");

        Console.WriteLine("\nDOM read: računam statistiko ...");
        var stats = _dom.ReadAndComputeStats(OutputPaths.DomAktivniPath, OutputPaths.DomKriticniPath);

        Console.WriteLine("\n--- STATISTIKA (DOM) ---");
        Console.WriteLine($"Aktivni študenti: {stats.aktivniCount}");
        Console.WriteLine($"Kritični študenti: {stats.kriticniCount}");
        Console.WriteLine($"Skupno vpisov (aktivni): {stats.totalVpisiAktivni}");
        Console.WriteLine($"Povprečna ocena (aktivni): {stats.avgOcenaAktivni:F2}");
    }

    // -----------------------------------------------------
    // 6) Build reports locally + serialize to Output/
    // -----------------------------------------------------
    private async Task GenerateAndSerializeReports()
    {
        EnsureCache();

        Console.WriteLine("Generiram 4 reporte lokalno (ReportFactory) ...");
        
        // TODO: pripravite posamezna poročila
        // uporabite objekt _factory

        var r1 = ""; // TODO

        var topN = AskInt("Top N", 5, min: 1, max: 100);
        var r2 = ""; // TODO

        var r3 = ""; // TODO

        var threshold = AskDouble("Threshold", 8.0, min: 1.0, max: 10.0);
        var r4 = ""; // TODO

        Console.WriteLine("Serializiram reporte v Output/ ...");
        
        SaveXml(r1, OutputPaths.ReportNoSubjectsPath);
        SaveXml(r2, OutputPaths.ReportTopStudentsPath);
        SaveXml(r3, OutputPaths.ReportSubjectStatsPath);
        SaveXml(r4, OutputPaths.ReportAboveAvgPath);

        Console.WriteLine($"OK. Reporti shranjeni v: {OutputPaths.OutputDir}");
    }

    // -----------------------------------------------------
    // 7) Deserialize reports from Output/ + print
    // -----------------------------------------------------
    private void DeserializeAndPrintReports()
    {
        // TODO
        Console.WriteLine("Deserializiram 4 reporte iz Output/ ...");

        var r1 = ""; // TODO
        var r2 = ""; // TODO
        var r3 = ""; // TODO
        var r4 = ""; // TODO

        Console.WriteLine("\n--- REPORTI (iz datotek) ---");
       /* Printers.PrintReport(r1);
        Console.WriteLine();
        Printers.PrintReport(r2);
        Console.WriteLine();
        Printers.PrintReport(r3);
        Console.WriteLine();
        Printers.PrintReport(r4);*/
    }

    // -----------------------------------------------------
    // XML helpers (SERIALIZACIJA / DESERIALIZACIJA)
    // -----------------------------------------------------
    private void SaveXml<T>(T obj, string path)
    {
        _serialization.SerializeToXml(obj, path);

        Console.WriteLine($"OK: {Path.GetFileName(path)}");
    }

    private T LoadXml<T>(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Datoteka ne obstaja: {path}");

        return _serialization.DeserializeFromXml<T>(path);
    }

    // -----------------------------------------------------
    // Console input helpers
    // -----------------------------------------------------
    private static string Ask(string label)
    {
        Console.Write($"{label}: ");
        return (Console.ReadLine() ?? "").Trim();
    }

    private static int AskInt(string label, int def, int min, int max)
    {
        Console.Write($"{label} [{def}]: ");
        var input = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(input)) return def;

        if (!int.TryParse(input, out var v)) return def;
        if (v < min) return min;
        if (v > max) return max;
        return v;
    }

    private static double AskDouble(string label, double def, double min, double max)
    {
        Console.Write($"{label} [{def}]: ");
        var input = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(input)) return def;

        if (!double.TryParse(
                input.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out var v))
            return def;

        if (v < min) return min;
        if (v > max) return max;
        return v;
    }
}