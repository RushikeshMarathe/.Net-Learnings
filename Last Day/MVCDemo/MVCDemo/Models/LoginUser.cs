using System.ComponentModel.DataAnnotations;

namespace MVCDemo.Models
{
    public class LoginUser
    {
        [Required(ErrorMessage ="User Name cannot be empty!")]
        public string UserName { get; set; }



        [Required(ErrorMessage = "Password cannot be empty!")]
        public string Password { get; set; }    
    }
}
