
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SmartQuizGenerator
{
    public class QuestionGenerator
    {
        private static readonly string[] StopWords =
        {
            "about", "after", "again", "being", "could",
            "every", "first", "from", "have", "their",
            "there", "these", "those", "which", "where",
            "while", "would", "should", "because", "other",
            "under", "between", "through", "before", "during",
            "this", "that", "with", "when", "what",
            "were", "they", "them", "then", "than",
            "into", "also", "only", "some", "such",
            "your", "will", "been", "more", "most",
            "using", "used", "each", "many", "much"
        };

        private static readonly Random random = new Random();

        public static List<QuizQuestion> Generate(string text)
        {
            List<QuizQuestion> result =
                new List<QuizQuestion>();

            HashSet<string> usedAnswers =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            HashSet<string> usedDistractors =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            var vocabulary = Regex.Matches(
                text, @"\b[a-zA-Z]{5,}\b")
                .Cast<Match>()
                .Select(m => m.Value)
                .Where(w => !StopWords.Contains(
                    w, StringComparer.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var sentences = Regex.Split(
                text, @"(?<=[.!?])\s+");

            foreach (string sentence in sentences)
            {
                string clean = Regex.Replace(
                    sentence.Trim(), @"\s+", " ");

                var words = Regex.Matches(
                    clean, @"\b[a-zA-Z]{5,}\b")
                    .Cast<Match>()
                    .Select(m => m.Value)
                    .ToList();

                if (words.Count < 5)
                    continue;

                string answer = words
                    .Where(w => !StopWords.Contains(
                        w, StringComparer.OrdinalIgnoreCase))
                    .OrderByDescending(w => w.Length)
                    .FirstOrDefault();

                if (string.IsNullOrWhiteSpace(answer))
                    continue;

                if (!usedAnswers.Add(answer))
                    continue;

                string pattern =
                    @"\b" + Regex.Escape(answer) + @"\b";

                string question = Regex.Replace(
                    clean,
                    pattern,
                    "________",
                    RegexOptions.IgnoreCase);

                // Avoid using other words from the same sentence.
                var sentenceWords = new HashSet<string>(
                    words, StringComparer.OrdinalIgnoreCase);

                var available = vocabulary
                    .Where(w =>
                        !w.Equals(answer,
                            StringComparison.OrdinalIgnoreCase)
                        && !sentenceWords.Contains(w))
                    .ToList();

                // Prefer distractors that have not been used before.
                var fresh = available
                    .Where(w => !usedDistractors.Contains(w))
                    .ToList();

                Shuffle(fresh);

                if (fresh.Count < 3)
                {
                    fresh = available
                        .Where(w => !fresh.Contains(w,
                            StringComparer.OrdinalIgnoreCase))
                        .ToList();

                    Shuffle(fresh);
                }

                List<string> choices = new List<string>
                {
                    answer
                };

                choices.AddRange(fresh.Take(3));

                // Fallback when the document has limited vocabulary.
                if (choices.Count < 4)
                {
                    var fallback = vocabulary
                        .Where(w => !choices.Contains(w,
                            StringComparer.OrdinalIgnoreCase))
                        .ToList();

                    Shuffle(fallback);

                    choices.AddRange(
                        fallback.Take(4 - choices.Count));
                }

                if (choices.Count < 4)
                {
                    usedAnswers.Remove(answer);
                    continue;
                }

                Shuffle(choices);

                foreach (string choice in choices)
                {
                    if (!choice.Equals(answer,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        usedDistractors.Add(choice);
                    }
                }

                result.Add(new QuizQuestion(
                    question,
                    answer,
                    choices
                ));

                if (result.Count >= 20)
                    break;
            }

            return result;
        }

        private static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
    }
}
