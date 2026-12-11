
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
            questions = data ?? new List<QuizQuestion>();

            if (questions.Count == 0)
            {
                MessageBox.Show("No quiz questions available.");
                Close();
                return;
            }

            Text = "Smart Quiz Generator";
            ClientSize = new Size(850, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 252);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 10);

            // HEADER
            Panel header = new Panel()
            {
                Location = new Point(0, 0),
                Size = new Size(850, 120),
                BackColor = Color.FromArgb(45, 85, 190)
            };

            Label title = new Label()
            {
                Text = "SMART QUIZ",
                Location = new Point(40, 20),
                Size = new Size(450, 50),
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = Color.White
            };

            Label subtitle = new Label()
            {
                Text = "AI-POWERED LEARNING SYSTEM",
                Location = new Point(45, 72),
                Size = new Size(400, 25),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White
            };

            lblScore = new Label()
            {
                Text = "Score: 0",
                Location = new Point(680, 35),
                Size = new Size(130, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            header.Controls.AddRange(new Control[]
            {
                title, subtitle, lblScore
            });

            // QUESTION COUNTER
            lblCounter = new Label()
            {
                Location = new Point(50, 140),
                Size = new Size(400, 30),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            // PROGRESS BAR
            progressBar = new ProgressBar()
            {
                Location = new Point(50, 175),
                Size = new Size(750, 18),
                Minimum = 0,
                Maximum = questions.Count,
                Value = 0
            };

            // QUESTION PANEL
            Panel questionPanel = new Panel()
            {
                Location = new Point(50, 215),
                Size = new Size(750, 145),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblQuestion = new Label()
            {
                Location = new Point(20, 15),
                Size = new Size(710, 115),
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(40, 50, 70)
            };

            questionPanel.Controls.Add(lblQuestion);

            // INSTRUCTION
            Label instruction = new Label()
            {
                Text = "SELECT THE CORRECT ANSWER:",
                Location = new Point(55, 375),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            // ANSWER CHOICES
            choices = new RadioButton[4];

            for (int i = 0; i < 4; i++)
            {
                choices[i] = new RadioButton()
                {
                    Location = new Point(60, 405 + (i * 43)),
                    Size = new Size(740, 37),
                    Font = new Font("Segoe UI", 10),
                    BackColor = Color.White,
                    Padding = new Padding(8),
                    AutoSize = false
                };
            }

            // FEEDBACK
            lblFeedback = new Label()
            {
                Location = new Point(50, 585),
                Size = new Size(750, 30),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // SUBMIT BUTTON
            btnSubmit = new Button()
            {
                Text = "SUBMIT ANSWER",
                Location = new Point(190, 630),
                Size = new Size(210, 45),
                BackColor = Color.FromArgb(45, 85, 190),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnSubmit.FlatAppearance.BorderSize = 0;

            // NEXT BUTTON
            btnNext = new Button()
            {
                Text = "NEXT QUESTION",
                Location = new Point(430, 630),
                Size = new Size(210, 45),
                BackColor = Color.FromArgb(30, 150, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Enabled = false,
                Cursor = Cursors.Hand
            };

            btnNext.FlatAppearance.BorderSize = 0;

            btnSubmit.Click += SubmitAnswer;
            btnNext.Click += NextQuestion;

            Controls.AddRange(new Control[]
            {
                header,
                lblCounter,
                progressBar,
                questionPanel,
                instruction,
                lblFeedback,
                btnSubmit,
                btnNext
            });

            Controls.AddRange(choices);

            DisplayQuestion();
        }

        // DISPLAY QUESTION
        private void DisplayQuestion()
        {
            answered = false;

            lblCounter.Text =
                "QUESTION " + (index + 1) +
                " OF " + questions.Count;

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

        // SUBMIT ANSWER
        private void SubmitAnswer(object sender, EventArgs e)
        {
            if (answered)
                return;

            RadioButton selected =
                choices.FirstOrDefault(c => c.Checked);

            if (selected == null)
            {
                MessageBox.Show(
                    "Please select an answer first.",
                    "No Answer Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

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

                lblFeedback.Text = "CORRECT! Great job!";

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

        // NEXT QUESTION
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

        // SHOW CUSTOM RESULTS FORM
        private void ShowResults()
        {
            double percentage =
                score * 100.0 / questions.Count;

            string remark;
            Color resultColor;

            if (percentage >= 90)
            {
                remark = "NAGSELPON TO!";
                resultColor = Color.FromArgb(30, 160, 100);
            }
            else if (percentage >= 80)
            {
                remark = "NICE KA DYAN!";
                resultColor = Color.FromArgb(45, 120, 190);
            }
            else if (percentage >= 75)
            {
                remark = "PWEDE NA!";
                resultColor = Color.FromArgb(230, 155, 40);
            }
            else
            {
                remark = "ARAYY KO PO!";
                resultColor = Color.FromArgb(220, 75, 75);
            }

            // CREATE RESULTS WINDOW
            Form resultForm = new Form()
            {
                Text = "Quiz Results",
                Size = new Size(550, 570),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(245, 247, 252),
                Font = new Font("Segoe UI", 10)
            };

            // HEADER
            Panel header = new Panel()
            {
                Location = new Point(0, 0),
                Size = new Size(550, 125),
                BackColor = Color.FromArgb(45, 85, 190)
            };

            Label title = new Label()
            {
                Text = "QUIZ COMPLETED!",
                Location = new Point(25, 30),
                Size = new Size(500, 45),
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label subtitle = new Label()
            {
                Text = "Here is your examination performance",
                Location = new Point(20, 80),
                Size = new Size(510, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            header.Controls.Add(title);
            header.Controls.Add(subtitle);

            // REMARK
            Label lblRemark = new Label()
            {
                Text = remark,
                Location = new Point(30, 150),
                Size = new Size(490, 50),
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = resultColor,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // SCORE PANEL
            Panel scorePanel = new Panel()
            {
                Location = new Point(35, 220),
                Size = new Size(480, 110),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblFinalScore = new Label()
            {
                Text = score + " / " + questions.Count,
                Location = new Point(20, 10),
                Size = new Size(440, 55),
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 85, 190),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblScoreDescription = new Label()
            {
                Text = "YOUR FINAL SCORE",
                Location = new Point(20, 70),
                Size = new Size(440, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            scorePanel.Controls.Add(lblFinalScore);
            scorePanel.Controls.Add(lblScoreDescription);

            // PERCENTAGE
            Label lblPercentage = new Label()
            {
                Text = "Overall Performance: " +
                       percentage.ToString("F1") + "%",
                Location = new Point(30, 350),
                Size = new Size(490, 30),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // PROGRESS BAR
            ProgressBar resultProgress = new ProgressBar()
            {
                Location = new Point(50, 390),
                Size = new Size(450, 22),
                Minimum = 0,
                Maximum = 100,
                Value = Math.Max(0, Math.Min(100,
                    (int)Math.Round(percentage)))
            };

            // CLOSE BUTTON
            Button btnClose = new Button()
            {
                Text = "CLOSE RESULTS",
                Location = new Point(150, 445),
                Size = new Size(250, 50),
                BackColor = Color.FromArgb(45, 85, 190),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnClose.FlatAppearance.BorderSize = 0;

            btnClose.Click += (s, e) =>
            {
                resultForm.Close();
            };

            resultForm.Controls.AddRange(new Control[]
            {
                header,
                lblRemark,
                scorePanel,
                lblPercentage,
                resultProgress,
                btnClose
            });

            // DISPLAY RESULTS FORM
            resultForm.ShowDialog(this);

            // CLOSE QUIZ AFTER RESULTS
            Close();
        }
    }
}
