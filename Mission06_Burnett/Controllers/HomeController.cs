using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Burnett.Models;

namespace Mission06_Burnett.Controllers;

public class HomeController : Controller
{
    private MovieCollectionContext _context;

    public HomeController(MovieCollectionContext temp) // constructor
    {
        _context = temp;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetToKnowJoel()
    {
        return View();
    }

    [HttpGet]
    public IActionResult EnterMovie()
    {
        return View();
    }

    [HttpPost]
    public IActionResult EnterMovie(Movie response)
    {
        if (ModelState.IsValid) // Checks if all [Required] and [MaxLength] rules are met
        {
            _context.Movies.Add(response); // Assuming your DbSet is named 'Movies'
            _context.SaveChanges();
            return View("Confirmation", response); // Or redirect to home
        }
        else // If validation fails, stay on the page and show errors
        {
            return View(response);
        }
    }
}