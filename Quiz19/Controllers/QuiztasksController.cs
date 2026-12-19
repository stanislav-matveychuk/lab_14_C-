using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quiz19.Data;
using Quiz19.Models;
using System.Security.Claims;

namespace Quiz19.Controllers;

[Authorize]
public class QuiztasksController : Controller
{
    private readonly ApplicationDbContext _context;

    public QuiztasksController(ApplicationDbContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        return View(await _context.Quiztasks.OrderByDescending(q => q.Id).ToListAsync());
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var quiztask = await _context.Quiztasks.FindAsync(id);
        if (quiztask == null)
            return NotFound();

        return View(quiztask);
    }

    [AllowAnonymous]
    public IActionResult ShowSearchForm()
    {
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ShowSearchResults(string? searchPhrase)
    {
        if (string.IsNullOrWhiteSpace(searchPhrase))
            return RedirectToAction(nameof(Index));

        searchPhrase = searchPhrase.Trim();
        ViewBag.SearchPhrase = searchPhrase;

        // Порівнюємо в C#, щоб пошук працював і для українських літер.
        var questions = await _context.Quiztasks.ToListAsync();
        var result = questions.Where(q => q.QuizQuestion.Contains(searchPhrase,
            StringComparison.OrdinalIgnoreCase)).ToList();

        return View("Index", result);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("QuizQuestion,QuizAnswer")] Quiztask quiztask)
    {
        if (!ModelState.IsValid)
            return View(quiztask);

        quiztask.OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        quiztask.Owner = User.Identity!.Name!.Split('@')[0];
        _context.Quiztasks.Add(quiztask);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<Quiztask?> FindMyQuestion(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return await _context.Quiztasks.FirstOrDefaultAsync(q =>
            q.Id == id && q.OwnerId != null && q.OwnerId == userId);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var quiztask = await FindMyQuestion(id);
        if (quiztask == null)
            return NotFound();

        return View(quiztask);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,QuizQuestion,QuizAnswer")] Quiztask quiztask)
    {
        var question = await FindMyQuestion(id);
        if (question == null || id != quiztask.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(quiztask);

        question.QuizQuestion = quiztask.QuizQuestion;
        question.QuizAnswer = quiztask.QuizAnswer;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var quiztask = await FindMyQuestion(id);
        if (quiztask == null)
            return NotFound();

        return View(quiztask);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var quiztask = await FindMyQuestion(id);
        if (quiztask == null)
            return NotFound();

        _context.Quiztasks.Remove(quiztask);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
