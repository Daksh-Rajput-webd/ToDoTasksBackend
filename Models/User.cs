using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ToDoTasksBackend.Models
{
    public class User
    {
        [Key]
        public Guid UserId { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Email { get; set; } = string.Empty.ToString();

        [JsonIgnore]
        public byte[]? PasswordHash { get; set; } = new byte[0];

        [JsonIgnore]
        public byte[]? PasswordSalt { get; set; } = new byte[0];

        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty.ToString();
        public bool EmailConfirmed { get; set; } = false;
    }
}
