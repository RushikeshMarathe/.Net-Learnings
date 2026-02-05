using System.ComponentModel.DataAnnotations;

namespace ActorsManagement.Models
{
    public class Artist
    {
        
        public int ArtistId { get; set; }


        [Required(ErrorMessage ="Name should not be empty!..")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email should not be empty!..")]
        public string Email { get; set; }


        [Required(ErrorMessage = "Contact should not be empty!..")]
        public string Contact { get; set; }


        public DateTime Date { get; set; }
    }
}
