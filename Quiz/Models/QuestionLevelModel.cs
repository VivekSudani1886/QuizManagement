
namespace QuizManagementSystem.Models
{
    
    using System.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    public class QuestionLevelModel
    {
        [Required(ErrorMessage = "QuestionLevel is required")]
        [MinLength(3, ErrorMessage = "QuestionLevel must be at least 3 characters long")]
        public string QuestionLevel { get; set; }

        public int? QuestionLevelID { get; set; }

        public int UserID { get; set;}

    }
}
