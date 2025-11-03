using System.Text.Json;
using System.Text;
using StudentFront.Models;

namespace StudentFront.Services;

public class StudentService
{
    private readonly HttpClient _httpClient;
    private readonly string baseUrl = "https://localhost:7015/api/Student";

    public StudentService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Student>?> GetAllAsync()
    {
        var response = await _httpClient.GetAsync(baseUrl);
        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<List<Student>>();
    }

    public async Task<Student?> GetAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Student>($"{baseUrl}/{id}");
    }

    public async Task CreateAsync(Student student)
    {
        await _httpClient.PostAsJsonAsync(baseUrl, student);
    }

    public async Task UpdateAsync(Student student)
    {
        await _httpClient.PutAsJsonAsync($"{baseUrl}/{student.RollNo}", student);
    }


    public async Task DeleteAsync(int id)
    {
        await _httpClient.DeleteAsync($"{baseUrl}/{id}");
    }
}
