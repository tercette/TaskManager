using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Pages.Tarefas;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context) => _context = context;

    [BindProperty]
    public Tarefa Tarefa { get; set; } = new();

    public IActionResult OnGet() => Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        Tarefa.Status = StatusTarefa.Pendente;
        Tarefa.CriadoEm = DateTime.Now;
        _context.Tarefas.Add(Tarefa);
        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}