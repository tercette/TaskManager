using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models;

public enum StatusTarefa
{
    Pendente,
    Concluída
}

public class Tarefa
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200)]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;

    public DateTime CriadoEm { get; set; } = DateTime.Now;
}