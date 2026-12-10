
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Npgsql;
using portfolio.Data;
using portfolio.Models;
using portfolio.ViewModels;

namespace portfolio.Controllers;

public class ProjectController : Controller
{
    private readonly ProjectRepository _projects;
    private readonly CourseRepository _courses;
    private readonly ProjectImageRepository _images;
    private readonly ProjectService _projectService;

    public ProjectController(
        ProjectRepository projects,
        CourseRepository courses,
        ProjectImageRepository images,
        ProjectService projectService)
    {
        _projects = projects;
        _courses = courses;
        _images = images;
        _projectService = projectService;
    }

    // LOAD COURSES FOR DROPDOWN
    private async Task LoadCoursesAsync()
    {
        var courses = await _courses.GetAllAsync();

        ViewBag.Courses = new SelectList(
            courses,
            "CourseId",
            "CourseName");
    }

    // LOAD EXISTING IMAGES
    private async Task LoadImagesAsync(ProjectFormViewModel model)
    {
        var images = await _images.GetByProjectIdAsync(
            model.ProjectId);

        model.ImageUrls = string.Join(
            Environment.NewLine,
            images.Select(image => image.ImageUrl));
    }

    // CONVERT IMAGE TEXT INTO A LIST
    private List<string> GetImageUrls(string? imageUrls)
    {
        return (imageUrls ?? string.Empty)
            .Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries)
            .Select(url => url.Trim())
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .ToList();
    }

    // VALIDATE IMAGE URLS
    private void ValidateImageUrls(List<string> imageUrls)
    {
        const string pattern = @"^https?://[^\s]+$";

        foreach (var url in imageUrls)
        {
            if (!Regex.IsMatch(
                url,
                pattern,
                RegexOptions.IgnoreCase))
            {
                ModelState.AddModelError(
                    nameof(ProjectFormViewModel.ImageUrls),
                    $"Invalid image URL: {url}");
            }
        }

        var duplicates = imageUrls
            .GroupBy(
                url => url,
                StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1);

        foreach (var duplicate in duplicates)
        {
            ModelState.AddModelError(
                nameof(ProjectFormViewModel.ImageUrls),
                $"Duplicate image URL: {duplicate.Key}");
        }
    }

    // CONVERT FORM TO PROJECT
    private Project ToProject(ProjectFormViewModel model)
    {
        return new Project
        {
            ProjectId = model.ProjectId,
            CourseId = model.CourseId,
            Title = model.Title,
            Description = model.Description,
            VideoUrl = model.VideoUrl
        };
    }

    // CONVERT PROJECT TO FORM
    private ProjectFormViewModel ToFormModel(Project project)
    {
        return new ProjectFormViewModel
        {
            ProjectId = project.ProjectId,
            CourseId = project.CourseId,
            Title = project.Title,
            Description = project.Description,
            VideoUrl = project.VideoUrl
        };
    }

    // DATABASE ERROR HANDLING
    private void AddDatabaseError(Exception exception)
    {
        var postgresException =
            exception as PostgresException ??
            exception.InnerException as PostgresException;

        if (postgresException == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "An unexpected error occurred. Please try again.");

            return;
        }

        switch (postgresException.SqlState)
        {
            case "23503":
                ModelState.AddModelError(
                    string.Empty,
                    "The selected course or project does not exist.");
                break;

            case "23505":
                ModelState.AddModelError(
                    string.Empty,
                    "A duplicate record or image URL already exists.");
                break;

            case "23514":
                ModelState.AddModelError(
                    string.Empty,
                    "The information does not meet the database rules.");
                break;

            default:
                ModelState.AddModelError(
                    string.Empty,
                    "A database error occurred. Please check your information.");
                break;
        }
    }

    // PUBLIC: DISPLAY ALL PROJECTS
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var projects = await _projects.GetAllAsync();

        return View(projects);
    }

    // PUBLIC: DISPLAY PROJECT DETAILS
    [AllowAnonymous]
    public async Task<IActionResult> Details(long id)
    {
        var project = await _projects.GetByIdAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        ViewBag.Images =
            await _images.GetByProjectIdAsync(id);

        return View(project);
    }

    // EDITOR ONLY: CREATE PROJECT - GET
    [HttpGet]
    [Authorize(Roles = "Editor")]
    public async Task<IActionResult> Create()
    {
        await LoadCoursesAsync();

        return View(new ProjectFormViewModel());
    }

    // EDITOR ONLY: CREATE PROJECT - POST
    [HttpPost]
    [Authorize(Roles = "Editor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ProjectFormViewModel model)
    {
        var imageUrls = GetImageUrls(model.ImageUrls);

        ValidateImageUrls(imageUrls);

        if (!ModelState.IsValid)
        {
            await LoadCoursesAsync();

            return View(model);
        }

        try
        {
            var project = ToProject(model);

            await _projectService.CreateWithImagesAsync(
                project,
                imageUrls);

            TempData["Success"] =
                "Project successfully added.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception)
        {
            AddDatabaseError(exception);

            await LoadCoursesAsync();

            return View(model);
        }
    }

    // EDITOR ONLY: EDIT PROJECT - GET
    [HttpGet]
    [Authorize(Roles = "Editor")]
    public async Task<IActionResult> Edit(long id)
    {
        var project = await _projects.GetByIdAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        var model = ToFormModel(project);

        await LoadImagesAsync(model);
        await LoadCoursesAsync();

        return View(model);
    }

    // EDITOR ONLY: EDIT PROJECT - POST
    [HttpPost]
    [Authorize(Roles = "Editor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        long id,
        ProjectFormViewModel model)
    {
        if (id != model.ProjectId)
        {
            return BadRequest();
        }

        var existingProject =
            await _projects.GetByIdAsync(id);

        if (existingProject == null)
        {
            return NotFound();
        }

        var imageUrls = GetImageUrls(model.ImageUrls);

        ValidateImageUrls(imageUrls);

        if (!ModelState.IsValid)
        {
            await LoadCoursesAsync();

            return View(model);
        }

        try
        {
            await _projectService.UpdateWithImagesAsync(
                ToProject(model),
                imageUrls);

            TempData["Success"] =
                "Project successfully updated.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception)
        {
            AddDatabaseError(exception);

            await LoadCoursesAsync();

            return View(model);
        }
    }

    // EDITOR ONLY: DELETE PROJECT - GET
    [HttpGet]
    [Authorize(Roles = "Editor")]
    public async Task<IActionResult> Delete(long id)
    {
        var project = await _projects.GetByIdAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        return View(project);
    }

    // EDITOR ONLY: DELETE PROJECT - POST
    [HttpPost]
    [ActionName("Delete")]
    [Authorize(Roles = "Editor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var project = await _projects.GetByIdAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        try
        {
            await _projects.DeleteAsync(id);

            TempData["Success"] =
                "Project successfully deleted.";
        }
        catch (Exception exception)
        {
            var postgresException =
                exception as PostgresException ??
                exception.InnerException as PostgresException;

            TempData["Error"] = postgresException?.SqlState switch
            {
                "23503" => "This project cannot be deleted because it is being used by another record.",
                "23505" => "A duplicate database record prevented deletion.",
                "23514" => "The database rules prevented deletion.",
                _ => "Unable to delete the project. Please try again."
            };
        }

        return RedirectToAction(nameof(Index));
    }
}
