using System.ComponentModel.DataAnnotations;

namespace Template.DTOs
{
    // This class is Data Transfer Object - defines what data comes in or goes out of the API
    public class UserDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(50)]
        public string LastName { get; set; }
        [Phone]
        public string Phone { get; set; }
        [EmailAddress]
        public string Email { get; set; }
    }

}
