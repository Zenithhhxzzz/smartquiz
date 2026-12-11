
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace SmartQuizGenerator
{
    public class AIQuizService
    {
        private static readonly HttpClient client = new HttpClient()
        {
            BaseAddress = new Uri("http://localhost:11434/"),
            Timeout = TimeSpan.FromMinutes(5)
        };

        private string lastError = "";

        public async Task<List<QuizQuestion>> GenerateQuizAsync(
            string documentText,
            int numberOfQuestions,
            string difficulty)
        {
            if (string.IsNullOrWhiteSpace(documentText))
                throw new Exception("The document has no readable text.");

            if (numberOfQuestions < 1 || numberOfQuestions > 50)
                throw new Exception("Choose between 1 and 50 questions.");

            if (string.IsNullOrWhiteSpace(difficulty))
                difficulty = "Easy";

            string text = documentText.Length > 8000
                ? documentText.Substring(0, 8000)
                : documentText;

            List<QuizQuestion> allQuestions =
                new List<QuizQuestion>();

            for (int i = 0; i < numberOfQuestions; i++)
            {
                bool success = false;

                // Retry up to 15 times.
                for (int attempt = 1; attempt <= 15; attempt++)
                {
                    QuizQuestion question =
                        await GenerateSingleQuestionAsync(
                            text,
                            difficulty,
                            allQuestions,
                            i + 1);

                    if (question == null)
                    {
                        Debug.WriteLine(
                            "Question " + (i + 1) +
                            " attempt " + attempt +
                            ": " + lastError);

                        continue;
                    }

                    // Check for duplicate questions.
                    bool duplicate = allQuestions.Any(q =>
                        Normalize(q.Question) ==
                        Normalize(question.Question));

                    if (duplicate)
                    {
                        lastError = "Duplicate question generated.";
                        continue;
                    }

                    allQuestions.Add(question);
                    success = true;

                    Debug.WriteLine(
                        "Question " + allQuestions.Count +
                        " successfully generated.");

                    break;
                }

                if (!success)
                {
                    throw new Exception(
                        "Generated " + allQuestions.Count +
                        " out of " + numberOfQuestions +
                        " questions.\n\n" +
                        "Last error: " + lastError +
                        "\n\nTry a different PDF or fewer questions.");
                }
            }

            return allQuestions;
        }

        private async Task<QuizQuestion> GenerateSingleQuestionAsync(
            string documentText,
            string difficulty,
            List<QuizQuestion> previousQuestions,
            int questionNumber)
        {
            lastError = "";

            string previous = string.Join(
                "\n",
                previousQuestions.Select((q, index) =>
                    (index + 1) + ". " + q.Question));

            string systemPrompt = @"
You are an expert educational quiz generator.

Generate EXACTLY ONE multiple-choice question.

IMPORTANT RULES:

1. Use ONLY the supplied study material.
2. Follow the requested difficulty.
3. Generate a meaningful question.
4. Provide exactly FOUR different choices.
5. Only ONE choice must be correct.
6. The correctAnswer must exactly match one choice.
7. Include a short explanation.
8. NEVER repeat previous questions.
9. NEVER ask the same question using different wording.
10. Test a DIFFERENT concept for every question.
11. Explore different chapters, paragraphs and sections.
12. Avoid using the same topic repeatedly.
13. Do not invent information.
14. Return valid JSON only.
15. Close every bracket and quotation mark.

RETURN THIS EXACT JSON FORMAT:

{
  ""questions"": [
    {
      ""question"": ""Write the question here."",
      ""choices"": [
        ""Choice A"",
        ""Choice B"",
        ""Choice C"",
        ""Choice D""
      ],
      ""correctAnswer"": ""Choice A"",
      ""explanation"": ""Explain the correct answer.""
    }
  ]
}

Do not return Markdown or additional text.
";

            var requestBody = new
            {
                model = "qwen2.5:3b",

                stream = false,

                format = "json",

                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = systemPrompt
                    },

                    new
                    {
                        role = "user",

                        content =
                            "Generate question number " +
                            questionNumber +
                            " out of the requested quiz.\n\n" +

                            "DIFFICULTY: " + difficulty +

                            "\n\nPREVIOUS QUESTIONS (DO NOT REPEAT):\n" +
                            (string.IsNullOrWhiteSpace(previous)
                                ? "No previous questions."
                                : previous) +

                            "\n\nIMPORTANT: Select a NEW concept " +
                            "that has not already been tested. " +
                            "Do not simply change the wording.\n\n" +

                            "STUDY MATERIAL:\n" +
                            documentText
                    }
                },

                options = new
                {
                    temperature = 0.8,
                    top_p = 0.9,
                    top_k = 40,
                    repeat_penalty = 1.3,
                    num_predict = 1200,
                    num_ctx = 8192
                }
            };

            try
            {
                using HttpResponseMessage response =
                    await client.PostAsJsonAsync(
                        "api/chat",
                        requestBody);

                string responseText =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Ollama error: " + responseText);
                }

                using JsonDocument apiJson =
                    JsonDocument.Parse(responseText);

                if (!TryGetProperty(
                    apiJson.RootElement,
                    out JsonElement message,
                    "message"))
                {
                    lastError = "Ollama did not return a message.";
                    return null;
                }

                if (!TryGetProperty(
                    message,
                    out JsonElement content,
                    "content"))
                {
                    lastError = "Ollama returned empty content.";
                    return null;
                }

                string quizJson = content.GetString() ?? "";

                if (string.IsNullOrWhiteSpace(quizJson))
                {
                    lastError = "The AI returned an empty response.";
                    return null;
                }

                quizJson = quizJson.Trim();

                // Remove Markdown code fences.
                if (quizJson.StartsWith("```"))
                {
                    int firstLine = quizJson.IndexOf('\n');

                    if (firstLine >= 0)
                        quizJson = quizJson.Substring(firstLine + 1);

                    int lastFence = quizJson.LastIndexOf("```");

                    if (lastFence >= 0)
                        quizJson = quizJson.Substring(0, lastFence);

                    quizJson = quizJson.Trim();
                }

                // Extract JSON object.
                int firstBrace = quizJson.IndexOf('{');
                int lastBrace = quizJson.LastIndexOf('}');

                if (firstBrace >= 0 && lastBrace > firstBrace)
                {
                    quizJson = quizJson.Substring(
                        firstBrace,
                        lastBrace - firstBrace + 1);
                }

                using JsonDocument quizDocument =
                    JsonDocument.Parse(quizJson);

                JsonElement root = quizDocument.RootElement;
                JsonElement item;

                if (TryGetProperty(
                    root,
                    out JsonElement questions,
                    "questions"))
                {
                    if (questions.ValueKind != JsonValueKind.Array ||
                        questions.GetArrayLength() == 0)
                    {
                        lastError = "The questions array is empty.";
                        return null;
                    }

                    item = questions[0];
                }
                else
                {
                    item = root;
                }

                if (item.ValueKind != JsonValueKind.Object)
                {
                    lastError = "Invalid question format.";
                    return null;
                }

                string question = GetString(
                    item, "question", "Question", "text");

                string answer = GetString(
                    item, "correctAnswer", "correct_answer",
                    "answer", "correct");

                string explanation = GetString(
                    item, "explanation", "Explanation");

                List<string> choices = new List<string>();

                if (TryGetProperty(
                    item,
                    out JsonElement choiceArray,
                    "choices", "options", "answers"))
                {
                    if (choiceArray.ValueKind == JsonValueKind.Array)
                    {
                        foreach (JsonElement choice in
                            choiceArray.EnumerateArray())
                        {
                            string value = "";

                            if (choice.ValueKind ==
                                JsonValueKind.String)
                            {
                                value = choice.GetString() ?? "";
                            }
                            else if (choice.ValueKind ==
                                JsonValueKind.Object)
                            {
                                value = GetString(
                                    choice,
                                    "text",
                                    "choice",
                                    "answer",
                                    "value");
                            }

                            if (!string.IsNullOrWhiteSpace(value))
                                choices.Add(value.Trim());
                        }
                    }
                }

                choices = choices
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (string.IsNullOrWhiteSpace(question))
                {
                    lastError = "Question text is missing.";
                    return null;
                }

                if (choices.Count != 4)
                {
                    lastError =
                        "Expected 4 choices but received " +
                        choices.Count + ".";

                    return null;
                }

                if (string.IsNullOrWhiteSpace(answer))
                {
                    lastError = "Correct answer is missing.";
                    return null;
                }

                // Support A, B, C, D answer formats.
                string trimmedAnswer = answer.Trim();

                if (trimmedAnswer.Length == 1)
                {
                    int index = "ABCD".IndexOf(
                        char.ToUpperInvariant(trimmedAnswer[0]));

                    if (index >= 0)
                        answer = choices[index];
                }

                // Match correct answer with actual choices.
                string matchingAnswer = choices.FirstOrDefault(x =>
                    Normalize(x) == Normalize(answer));

                if (matchingAnswer == null)
                {
                    matchingAnswer = choices.FirstOrDefault(x =>
                        Normalize(x) ==
                        Normalize(RemoveOptionPrefix(answer)));
                }

                if (matchingAnswer == null)
                {
                    lastError =
                        "Correct answer does not match any choice.";

                    return null;
                }

                return new QuizQuestion
                {
                    Question = question.Trim(),
                    CorrectAnswer = matchingAnswer,
                    Choices = choices,
                    Explanation = explanation
                };
            }
            catch (JsonException ex)
            {
                lastError = "Invalid JSON: " + ex.Message;
                return null;
            }
            catch (TaskCanceledException)
            {
                throw new Exception(
                    "Ollama timed out. Please try again.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception(
                    "Cannot connect to Ollama. Make sure Ollama is running.\n" +
                    ex.Message);
            }
        }

        private static bool TryGetProperty(
            JsonElement element,
            out JsonElement value,
            params string[] names)
        {
            if (element.ValueKind != JsonValueKind.Object)
            {
                value = default(JsonElement);
                return false;
            }

            foreach (JsonProperty property in
                element.EnumerateObject())
            {
                foreach (string name in names)
                {
                    if (string.Equals(
                        property.Name,
                        name,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        value = property.Value;
                        return true;
                    }
                }
            }

            value = default(JsonElement);
            return false;
        }

        private static string GetString(
            JsonElement element,
            params string[] names)
        {
            if (!TryGetProperty(
                element,
                out JsonElement value,
                names))
                return "";

            return value.ValueKind == JsonValueKind.String
                ? value.GetString() ?? ""
                : "";
        }

        private static string Normalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "";

            return new string(
                value.ToLowerInvariant()
                    .Where(char.IsLetterOrDigit)
                    .ToArray());
        }

        private static string RemoveOptionPrefix(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "";

            string trimmed = value.Trim();

            if (trimmed.Length >= 3 &&
                "ABCD".Contains(
                    char.ToUpperInvariant(trimmed[0])) &&
                (trimmed[1] == '.' ||
                 trimmed[1] == ')' ||
                 trimmed[1] == ':'))
            {
                return trimmed.Substring(2).Trim();
            }

            return trimmed;
        }
    }
}
