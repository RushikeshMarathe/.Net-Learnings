using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace Student.Models
{
    public class User
    {
        [Required(ErrorMessage ="User Name can't be NULL")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password can't be NULL")]
        public string Password { get; set; }
    }
}
