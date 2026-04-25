using System.ComponentModel.DataAnnotations;

namespace CrudAppUsingASPCoreWebAPI.Models
{
public class Student
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Student Name is required")]
    public string StudentName { get; set; }
    [Required(ErrorMessage = "Gender is required")]
    public string StudentGender { get; set; }

    [Required(ErrorMessage = "Age is required")]
    [Range(20, 100, ErrorMessage = "Age must be between 20 and 100")]
    public int Age { get; set; }
    [Required(ErrorMessage = "Standard is required")]
    public int Standard { get; set; }
    [Required(ErrorMessage = "Father Name is required")]
    public string FatherName { get; set; }  
}

}