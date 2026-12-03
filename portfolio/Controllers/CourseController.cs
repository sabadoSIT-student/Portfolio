
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using portfolio.Data;
using portfolio.Models;

namespace portfolio.Controllers;

public class CourseController : Controller
{
    private readonly CourseRepository _courses;

    public CourseController(CourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<IActionResult> Index()
    {
        var courses = await _courses.GetAllAsync();
        return View(courses);
    }

    public async Task<IActionResult> Details(long id)
    {
        var course = await _courses.GetByIdAsync(id);

        if (course == null)
            return NotFound();

        return View(course);
    }

    public IActionResult Create()
    {
        return View(new Course());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        if (!ModelState.IsValid)
            return View(course);

        try
        {
            await _courses.AddAsync(course);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
            when (ex.SqlState == "23505")
        {
            ModelState.AddModelError(
                "CourseCode",
                "This course code already exists.");

            return View(course);
        }
        catch (PostgresException ex)
            when (ex.SqlState == "23514")
        {
            ModelState.AddModelError(
                string.Empty,
                "The course information does not meet the database rules.");

            return View(course);
        }
        catch
        {
            ModelState.AddModelError(
                string.Empty,
                "An unexpected error occurred while saving the course.");

            return View(course);
        }
    }

    public async Task<IActionResult> Edit(long id)
    {
        var course = await _courses.GetByIdAsync(id);

        if (course == null)
            return NotFound();

        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, Course course)
    {
        if (id != course.CourseId)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(course);

        var existingCourse = await _courses.GetByIdAsync(id);

        if (existingCourse == null)
            return NotFound();

        try
        {
            await _courses.UpdateAsync(course);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
            when (ex.SqlState == "23505")
        {
            ModelState.AddModelError(
                "CourseCode",
                "This course code already exists.");

            return View(course);
        }
        catch (PostgresException ex)
            when (ex.SqlState == "23514")
        {
            ModelState.AddModelError(
                string.Empty,
                "The course information does not meet the database rules.");

            return View(course);
        }
        catch
        {
            ModelState.AddModelError(
                string.Empty,
                "An unexpected error occurred while updating the course.");

            return View(course);
        }
    }

    public async Task<IActionResult> Delete(long id)
    {
        var course = await _courses.GetByIdAsync(id);

        if (course == null)
            return NotFound();

        return View(course);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var course = await _courses.GetByIdAsync(id);

        if (course == null)
            return NotFound();

        try
        {
            await _courses.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
            when (ex.SqlState == "23503")
        {
            TempData["Error"] =
                "This course cannot be deleted because it has related records.";

            return RedirectToAction(nameof(Index));
        }
        catch
        {
            TempData["Error"] =
                "An unexpected error occurred while deleting the course.";

            return RedirectToAction(nameof(Index));
        }
    }
}
