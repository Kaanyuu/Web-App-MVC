using System.ComponentModel.DataAnnotations;

namespace WebAppMVC.Models;

public class StudentInputModel
{
    [Required(ErrorMessage = "Course is required.")]
    [Display(Name = "Course")]
    public string Course { get; set; } = string.Empty;
}