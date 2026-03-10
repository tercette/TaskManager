using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Pages.Tarefas;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context) => _context = context;

    public List<Tarefa> ListaTarefas { get; set; } = new();

    public async Task OnGetAsync()
    {
        ListaTarefas = await _context.Tarefas
            .OrderByDescending(t => t.CriadoEm)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostConcluirAsync(int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa is not null)
        {
            tarefa.Status = StatusTarefa.Concluída;
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa is not null)
        {
            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
