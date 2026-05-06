namespace QuizManagementSystem.Models
{
    public class CountModel
    {
        public int QuizCount { get; set; }

        public int QuizWiseQuestionCount { get; set; }

        public int QuestionLevelCount { get; set; }

        public int UserCount { get; set; }

        public int QuestionCount { get; set; }

        public int EasyCount {  get; set; }
        public int MediumCount { get; set; }

        public int HardCount { get; set; }

        public string? EasyQuestionList { get; set; }
        public string? MediumQuestionList { get; set;}

        public string? HardQuestionList { get; set; }


    }
}
