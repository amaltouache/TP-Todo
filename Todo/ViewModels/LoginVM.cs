using System.ComponentModel.DataAnnotations;

namespace Todo.ViewModels
{
    public class LoginVM
    {
        [Required]
        public string login { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
