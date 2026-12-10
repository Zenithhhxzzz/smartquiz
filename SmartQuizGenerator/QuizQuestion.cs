using System.Collections.Generic;

namespace SmartQuizGenerator
{
    public class QuizQuestion
    {
        public string Question { get; set; }
        public string CorrectAnswer { get; set; }
        public List<string> Choices { get; set; }

        public QuizQuestion(string question,
            string answer, List<string> choices)
        {
            Question = question;
            CorrectAnswer = answer;
            Choices = choices;
        }
    }
}