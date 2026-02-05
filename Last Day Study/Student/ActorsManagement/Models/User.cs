using System.ComponentModel.DataAnnotations;

namespace ActorsManagement.Models
{
    public class User
    {
        [Required(ErrorMessage ="User must be required!..")]
        public string UserName { get; set; }

        [Required(ErrorMessage ="Password required!..")]
        public string Password { get; set; }
    }
}
