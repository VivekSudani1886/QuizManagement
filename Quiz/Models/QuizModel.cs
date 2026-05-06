using System.ComponentModel.DataAnnotations;

namespace QuizManagementSystem.Models
{
    public class QuizModel
    {
        public int? QuizID { get; set; }

        [Required]
        [StringLength(100)]
        public string QuizName{ get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Total questions must be at least 1.")]
        public int TotalQuestions { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime QuizDate { get; set; }

        public int UserID {  get; set; }
    }
   

}

