namespace QuizManagementSystem.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class QuestionModel
    {
        public int? QuestionID { get; set; }

        public int? QuestionLevelID { get; set; }

        public int UserID { get; set; }

        [Required(ErrorMessage = "Question text is required")]
        [MinLength(3, ErrorMessage = "Question text must be at least 3 characters long")]
        public string QuestionText { get; set; }

        [Required(ErrorMessage = "Question type is required")]
        public bool QuestionType { get; set; }

        [Required]
        public bool IsActive { get; set; }
        [Required(ErrorMessage = "Please enter Option A.")]
        [StringLength(200, ErrorMessage = "Option A cannot exceed 200 characters.")]
        public string OptionA { get; set; }

        [Required(ErrorMessage = "Please enter Option B.")]
        [StringLength(200, ErrorMessage = "Option B cannot exceed 200 characters.")]
        public string OptionB { get; set; }

        [Required(ErrorMessage = "Please enter Option C.")]
        [StringLength(200, ErrorMessage = "Option C cannot exceed 200 characters.")]
        public string OptionC { get; set; }

        [Required(ErrorMessage = "Please enter Option D.")]
        [StringLength(200, ErrorMessage = "Option D cannot exceed 200 characters.")]
        public string OptionD { get; set; }

        [Required(ErrorMessage = "Correct option is required")]
        public string CorrectOption { get; set; }

        [Required(ErrorMessage = "Question marks are required")]
        [Range(1, int.MaxValue, ErrorMessage = "Question marks must be at least 1")]
        public int QuestionMarks { get; set; }

        //[Required(ErrorMessage = "Question level is required")]
        //public string? QuestionLevel { get; set; }
    }

    public class QuestionLevelDropDownModel
    {
        public int QuestionLevelID { get; set; }
        public string QuestionLevel { get; set; }
    }
}
