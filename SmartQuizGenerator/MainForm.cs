
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SmartQuizGenerator
{
    public partial class MainForm : Form
    {
        private string documentText = "";

        private List<QuizQuestion> questions =
            new List<QuizQuestion>();

        private Label lblFile;
        private Label lblTotal;
        private Label lblStatus;

        public MainForm()
        {
            InitializeComponent();

            Text = "Smart Quiz Generator";
            Size = new Size(850, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 252);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            BuildInterface();
        }

        private void BuildInterface()
        {
            Panel header = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 105,
                BackColor = Color.FromArgb(45, 85, 190)
            };

            Label title = new Label()
            {
                Text = "SMART QUIZ GENERATOR",
                Location = new Point(30, 20),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 23, FontStyle.Bold)
            };

            Label subtitle = new Label()
            {
                Text = "Upload your learning materials and create quizzes",
                Location = new Point(35, 65),
                AutoSize = true,
                ForeColor = Color.White
            };

            header.Controls.Add(title);
            header.Controls.Add(subtitle);

            Label welcome = new Label()
            {
                Text = "Welcome to your Learning Dashboard!",
                Location = new Point(55, 135),
                AutoSize = true,
                Font = new Font("Segoe UI", 17, FontStyle.Bold)
            };

            lblFile = new Label()
            {
                Text = "No document uploaded",
                Location = new Point(60, 205),
                Size = new Size(700, 30)
            };

            lblTotal = new Label()
            {
                Text = "Generated Questions: 0",
                Location = new Point(60, 245),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            lblStatus = new Label()
            {
                Text = "Please upload a document to begin.",
                Location = new Point(60, 285),
                Size = new Size(700, 30)
            };

            Button btnUpload = MakeButton(
                "UPLOAD FILE", 60, 350);

            Button btnGenerate = MakeButton(
                "GENERATE QUESTIONS", 450, 350);

            Button btnStudy = MakeButton(
                "STUDY MODE", 60, 445);

            Button btnQuiz = MakeButton(
                "TAKE QUIZ", 450, 445);

            Button btnExit = MakeButton(
                "EXIT", 255, 525);

            btnUpload.Click += (s, e) =>
            {
                using (OpenFileDialog dialog =
                    new OpenFileDialog())
                {
                    dialog.Filter =
                        "Supported Files|*.pdf;*.docx;*.txt";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            string loaded =
                                DocumentReader.ReadFile(
                                    dialog.FileName);

                            if (string.IsNullOrWhiteSpace(loaded))
                            {
                                MessageBox.Show(
                                    "No readable text found.");
                                return;
                            }

                            documentText = loaded;
                            questions.Clear();

                            lblFile.Text =
                                "Uploaded: " +
                                Path.GetFileName(dialog.FileName);

                            lblTotal.Text =
                                "Generated Questions: 0";

                            lblStatus.Text =
                                "Document uploaded successfully!";

                            MessageBox.Show(
                                "File uploaded successfully!");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
            };

            btnGenerate.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(documentText))
                {
                    MessageBox.Show(
                        "Upload a document first.");
                    return;
                }

                questions =
                    QuestionGenerator.Generate(documentText);

                lblTotal.Text =
                    "Generated Questions: " + questions.Count;

                lblStatus.Text = questions.Count > 0
                    ? "Questions generated successfully!"
                    : "No suitable questions found.";

                MessageBox.Show(
                    questions.Count +
                    " questions generated!");
            };

            btnStudy.Click += (s, e) =>
            {
                if (questions.Count == 0)
                {
                    MessageBox.Show(
                        "Generate questions first.");
                    return;
                }

                using (StudyForm form =
                    new StudyForm(questions))
                {
                    form.ShowDialog();
                }
            };

            btnQuiz.Click += (s, e) =>
            {
                if (questions.Count == 0)
                {
                    MessageBox.Show(
                        "Generate questions first.");
                    return;
                }

                using (QuizForm form =
                    new QuizForm(questions))
                {
                    form.ShowDialog();
                }
            };

            btnExit.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                header, welcome, lblFile,
                lblTotal, lblStatus, btnUpload,
                btnGenerate, btnStudy, btnQuiz, btnExit
            });
        }

        private Button MakeButton(
            string text, int x, int y)
        {
            return new Button()
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(330, 60),
                BackColor = Color.FromArgb(45, 85, 190),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
        }
    }
}
