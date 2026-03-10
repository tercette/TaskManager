using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Pages.Tarefas;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context) => _context = context;

    [BindProperty]
    public Tarefa Tarefa { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa is null) return NotFound();
        Tarefa = tarefa;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var tarefa = await _context.Tarefas.FindAsync(Tarefa.Id);
        if (tarefa is null) return NotFound();

        tarefa.Titulo = Tarefa.Titulo;
        tarefa.Status = Tarefa.Status;
        await _context.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}
