
using System.Collections.Generic;

namespace SmartQuizGenerator
{
    public class QuizQuestion
    {
        public string Question { get; set; } = "";

        public string CorrectAnswer { get; set; } = "";

        public List<string> Choices { get; set; } = new List<string>();

        public string Explanation { get; set; } = "";

        // Default constructor
        public QuizQuestion()
        {
        }

        // Constructor for your existing QuestionGenerator
        public QuizQuestion(
            string question,
            string correctAnswer,
            List<string> choices)
        {
            Question = question;
            CorrectAnswer = correctAnswer;
            Choices = choices;
        }
    }
}
