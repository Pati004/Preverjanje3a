using System.Net;
using System.Xml.Serialization;
using Core.Models;

namespace StudentClient.ConsoleApp;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(string baseUrl)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(NormalizeBaseUrl(baseUrl)),
            //Timeout = TimeSpan.FromSeconds(10)
        };

        // XML ONLY
        _http.DefaultRequestHeaders.Accept.Clear();
        _http.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/xml")
        );
    }

    private static string NormalizeBaseUrl(string url)
    {
        url = url.Trim();
        if (!url.EndsWith("/")) url += "/";
        return url;
    }

    private async Task<T> GetXmlAsync<T>(string url)
    {
        var response = await _http.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new InvalidOperationException("Vir ne obstaja (404).");

        response.EnsureSuccessStatusCode();

        var xml = await response.Content.ReadAsStringAsync();

        var serializer = new XmlSerializer(typeof(T));
        using var reader = new StringReader(xml);

        return (T)serializer.Deserialize(reader)!;
    }

    public Task<List<Student>> GetAllStudentsAsync()
        => GetXmlAsync<List<Student>>("api/students");

    public async Task<Student?> GetStudentAsync(string vpisna)
    {
        try
        {
            return await GetXmlAsync<Student>($"api/students/{Uri.EscapeDataString(vpisna)}");
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    public Task<List<Predmet>> GetSubjectsAsync(string vpisna)
        => GetXmlAsync<List<Predmet>>($"api/students/{Uri.EscapeDataString(vpisna)}/subjects");
}