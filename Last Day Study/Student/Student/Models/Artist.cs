using System.ComponentModel.DataAnnotations;

namespace Student.Models
{
    public class Artist
    {

       
        public int No { get; set; }

        [Required(ErrorMessage =" Name cant be Null")]
        public string Name { get; set; }

        [Required(ErrorMessage = " Email cant be Null")]
        public string Email { get; set; }

        [Required(ErrorMessage = " Contact cant be Null")]
        public string Contact { get; set; }
        
    }
}
