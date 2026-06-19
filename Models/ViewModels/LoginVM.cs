using System.ComponentModel.DataAnnotations;

namespace NexusHR.Models.ViewModels
{
    public class LoginVM
    {
        [Required]
        [EmailAddress]
        public string Correo { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}