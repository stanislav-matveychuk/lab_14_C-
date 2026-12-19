using System.ComponentModel.DataAnnotations;

namespace Quiz19.Models;

public class Quiztask
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть запитання")]
    [Display(Name = "Запитання")]
    public string QuizQuestion { get; set; } = "";

    [Required(ErrorMessage = "Введіть відповідь")]
    [Display(Name = "Відповідь")]
    public string QuizAnswer { get; set; } = "";

    public string? OwnerId { get; set; }

    [Display(Name = "Автор")]
    public string Owner { get; set; } = "";
}

