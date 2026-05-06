    using System.ComponentModel.DataAnnotations;

namespace QuizManagementSystem.Models
{
    public class QuizWiseQuestionsModel
    {
        public int? QuizWiseQuestionsID { get; set; }


        [Required]
        public int QuizID { get; set; }

        [Required]
        public int QuestionID { get; set; }

        [Required]
        public int UserID { get; set; }

        public DateTime Modified { get; set; }

    }
    public class QuizDropDown
    {
        public int QuizID { get; set; }
        public string QuizName { get; set; }
    }
    public class QuestionDropDown
    {
        public int QuestionID { get; set; }
        public string QuestionText { get; set; }
    }

    public class UserDropDown
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
    }


}
