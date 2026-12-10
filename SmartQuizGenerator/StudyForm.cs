
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SmartQuizGenerator
{
    public class StudyForm : Form
    {
        private List<QuizQuestion> questions;
        private int index = 0;
        private bool showAnswer = false;

        private Label lblCounter;
        private Label lblQuestion;
        private Button btnFlip;

        public StudyForm(List<QuizQuestion> data)
        {
            questions = data;

            Text = "Study Mode";
            Size = new Size(750, 540);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 252);

            Label title = new Label()
            {
                Text = "STUDY MODE",
                Location = new Point(255, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 85, 190)
            };

            lblCounter = new Label()
            {
                Location = new Point(275, 100),
                Size = new Size(180, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Panel card = new Panel()
            {
                Location = new Point(75, 150),
                Size = new Size(580, 220),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblQuestion = new Label()
            {
                Location = new Point(25, 25),
                Size = new Size(530, 170),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(lblQuestion);

            btnFlip = new Button()
            {
                Text = "SHOW ANSWER",
                Location = new Point(265, 395),
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(45, 85, 190),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Button btnPrevious = new Button()
            {
                Text = "PREVIOUS",
                Location = new Point(95, 455),
                Size = new Size(150, 40)
            };

            Button btnNext = new Button()
            {
                Text = "NEXT",
                Location = new Point(500, 455),
                Size = new Size(150, 40)
            };

            btnFlip.Click += (s, e) =>
            {
                showAnswer = !showAnswer;
                btnFlip.Text = showAnswer
                    ? "SHOW QUESTION" : "SHOW ANSWER";

                DisplayQuestion();
            };

            btnPrevious.Click += (s, e) =>
            {
                if (index > 0)
                {
                    index--;
                    showAnswer = false;
                    btnFlip.Text = "SHOW ANSWER";
                    DisplayQuestion();
                }
            };

            btnNext.Click += (s, e) =>
            {
                if (index < questions.Count - 1)
                {
                    index++;
                    showAnswer = false;
                    btnFlip.Text = "SHOW ANSWER";
                    DisplayQuestion();
                }
            };

            Controls.AddRange(new Control[]
            {
                title, lblCounter, card,
                btnFlip, btnPrevious, btnNext
            });

            DisplayQuestion();
        }

        private void DisplayQuestion()
        {
            lblCounter.Text =
                $"Question {index + 1} of {questions.Count}";

            lblQuestion.Text = showAnswer
                ? "ANSWER:\n\n" + questions[index].CorrectAnswer
                : questions[index].Question;
        }
    }
}
