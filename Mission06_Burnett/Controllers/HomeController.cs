using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // REQUIRED for .Include() to work
using Mission06_Burnett.Models;
using System.Linq;

namespace Mission06_Burnett.Controllers;

public class HomeController : Controller
{
    private MovieCollectionContext _context;

    public HomeController(MovieCollectionContext temp)
    {
        _context = temp;
    }

    public IActionResult Index() => View();

    public IActionResult GetToKnowJoel() => View();

    // --- UPDATED ACTIONS FOR MISSION 07 ---

    public IActionResult MovieList()
    {
        // This solves your 'no such column' error by joining the tables
        var movies = _context.Movies
            .Include(x => x.Category) 
            .OrderBy(x => x.Title)
            .ToList();
            
        return View(movies);
    }

    [HttpGet]
    public IActionResult EnterMovie()
    {
        // Fill the dropdown with category names from the database
        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();

        return View("EnterMovie", new Movie());
    }

    [HttpPost]
    public IActionResult EnterMovie(Movie response)
    {
        if (ModelState.IsValid) // Validates 1888 limit and Required fields
        {
            _context.Movies.Add(response);
            _context.SaveChanges();
            return RedirectToAction("MovieList");
        }
        
        ViewBag.Categories = _context.Categories.ToList();
        return View(response);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        ViewBag.Categories = _context.Categories.ToList();

        var recordToEdit = _context.Movies
            .Single(x => x.MovieId == id);

        return View("EnterMovie", recordToEdit);
    }

    [HttpPost]
    public IActionResult Edit(Movie updatedInfo)
    {
        if (ModelState.IsValid)
        {
            _context.Update(updatedInfo);
            _context.SaveChanges();
            return RedirectToAction("MovieList");
        }

        ViewBag.Categories = _context.Categories.ToList();
        return View("EnterMovie", updatedInfo);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var recordToDelete = _context.Movies
            .Single(x => x.MovieId == id);

        _context.Movies.Remove(recordToDelete);
        _context.SaveChanges();

        return RedirectToAction("MovieList");
    }
}