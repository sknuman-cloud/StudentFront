using Microsoft.AspNetCore.Mvc;
using StudentFront.Models;
using StudentFront.Services;

namespace StudentFront.Controllers;

public class StudentController : Controller
{
    private readonly StudentService _service;

    public StudentController(StudentService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var students = await _service.GetAllAsync();
        return View(students);
    }

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Student student)
    {
        await _service.CreateAsync(student);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await _service.GetAsync(id);
        return View(student);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Student student)
    {
        await _service.UpdateAsync(student);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}