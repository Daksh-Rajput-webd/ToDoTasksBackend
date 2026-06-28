using System.ComponentModel.DataAnnotations;

namespace ToDoTasksBackend.DTOs
{
    public class RegisterDTO
    {

        [Required]
        [StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Email { get; set; } = string.Empty.ToString();

        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty.ToString();

        [Required]
        public string Password { get; set; } = string.Empty.ToString();


    }
}
