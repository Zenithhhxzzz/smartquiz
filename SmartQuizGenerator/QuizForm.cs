
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SmartQuizGenerator
{
    public class QuizForm : Form
    {
        private List<QuizQuestion> questions;
        private int index = 0;
        private int score = 0;

        private Label lblCounter;
        private Label lblQuestion;
        private Label lblScore;
        private Label lblFeedback;

        private RadioButton[] choices;
        private ProgressBar progressBar;

        private Button btnSubmit;
        private Button btnNext;

        private bool answered = false;

        public QuizForm(List<QuizQuestion> data)
        {
            questions = data;

            Text = "Smart Quiz - Examination";
            Size = new Size(800, 670);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 252);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label title = new Label()
            {
                Text = "SMART QUIZ",
                Location = new Point(40, 25),
                Size = new Size(400, 45),
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 85, 190)
            };

            lblScore = new Label()
            {
                Text = "Score: 0",
                Location = new Point(620, 35),
                Size = new Size(130, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            lblCounter = new Label()
            {
                Location = new Point(45, 95),
                Size = new Size(400, 30),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            progressBar = new ProgressBar()
            {
                Location = new Point(45, 130),
                Size = new Size(690, 18),
                Minimum = 0,
                Maximum = questions.Count,
                Value = 0
            };

            Panel questionPanel = new Panel()
            {
                Location = new Point(45, 175),
                Size = new Size(690, 145),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblQuestion = new Label()
            {
                Location = new Point(20, 15),
                Size = new Size(650, 115),
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(40, 50, 70)
            };

            questionPanel.Controls.Add(lblQuestion);

            Label instruction = new Label()
            {
                Text = "SELECT THE CORRECT ANSWER:",
                Location = new Point(50, 335),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            choices = new RadioButton[4];

            for (int i = 0; i < 4; i++)
            {
                choices[i] = new RadioButton()
                {
                    Location = new Point(65, 370 + (i * 45)),
                    Size = new Size(660, 38),
                    Font = new Font("Segoe UI", 11),
                    BackColor = Color.White,
                    Padding = new Padding(8),
                    AutoSize = false
                };

                Controls.Add(choices[i]);
            }

            lblFeedback = new Label()
            {
                Location = new Point(50, 550),
                Size = new Size(690, 30),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnSubmit = new Button()
            {
                Text = "SUBMIT ANSWER",
                Location = new Point(180, 590),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(45, 85, 190),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            btnNext = new Button()
            {
                Text = "NEXT QUESTION",
                Location = new Point(410, 590),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(30, 150, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Enabled = false
            };

            btnSubmit.Click += SubmitAnswer;
            btnNext.Click += NextQuestion;

            Controls.AddRange(new Control[]
            {
                title,
                lblScore,
                lblCounter,
                progressBar,
                questionPanel,
                instruction,
                lblFeedback,
                btnSubmit,
                btnNext
            });

            DisplayQuestion();
        }

        private void DisplayQuestion()
        {
            answered = false;

            lblCounter.Text =
                "Question " + (index + 1) +
                " of " + questions.Count;

            lblQuestion.Text =
                questions[index].Question;

            progressBar.Value = index;

            lblFeedback.Text = "";
            lblFeedback.ForeColor = Color.Black;

            for (int i = 0; i < 4; i++)
            {
                choices[i].Text =
                    (char)('A' + i) + ". " +
                    questions[index].Choices[i];

                choices[i].Checked = false;
                choices[i].Enabled = true;
                choices[i].ForeColor = Color.Black;
            }

            btnSubmit.Enabled = true;
            btnNext.Enabled = false;

            btnNext.Text =
                index == questions.Count - 1
                ? "VIEW RESULTS"
                : "NEXT QUESTION";
        }

        private void SubmitAnswer(object sender, EventArgs e)
        {
            if (answered)
                return;

            RadioButton selected = choices
                .FirstOrDefault(c => c.Checked);

            if (selected == null)
            {
                MessageBox.Show(
                    "Please select an answer first.");
                return;
            }

            answered = true;

            string selectedAnswer =
                selected.Text.Substring(3);

            string correctAnswer =
                questions[index].CorrectAnswer;

            if (selectedAnswer.Equals(
                correctAnswer,
                StringComparison.OrdinalIgnoreCase))
            {
                score++;

                lblFeedback.Text =
                    "CORRECT! Great job!";

                lblFeedback.ForeColor =
                    Color.FromArgb(20, 145, 80);
            }
            else
            {
                lblFeedback.Text =
                    "INCORRECT! Correct answer: " +
                    correctAnswer;

                lblFeedback.ForeColor =
                    Color.FromArgb(210, 55, 55);
            }

            lblScore.Text = "Score: " + score;

            foreach (RadioButton choice in choices)
            {
                choice.Enabled = false;
            }

            btnSubmit.Enabled = false;
            btnNext.Enabled = true;

            progressBar.Value = index + 1;
        }

        private void NextQuestion(object sender, EventArgs e)
        {
            if (!answered)
                return;

            index++;

            if (index >= questions.Count)
            {
                ShowResults();
                return;
            }

            DisplayQuestion();
        }

        private void ShowResults()
        {
            double percentage =
                score * 100.0 / questions.Count;

            string remark;

            if (percentage >= 90)
                remark = "Excellent!";
            else if (percentage >= 80)
                remark = "Very Good!";
            else if (percentage >= 75)
                remark = "Good Job!";
            else
                remark = "Keep Practicing!";

            MessageBox.Show(
                "QUIZ COMPLETED!\n\n" +
                "Your Score: " + score +
                " / " + questions.Count +
                "\nPercentage: " +
                percentage.ToString("F1") + "%" +
                "\n\n" + remark,
                "Final Quiz Results",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            Close();
        }
    }
}
