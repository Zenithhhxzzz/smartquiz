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

        private ComboBox cmbDifficulty;
        private NumericUpDown numQuestions;
        private Button btnGenerateAI;

        public MainForm()
        {
            InitializeComponent();

            Text = "Smart Quiz Generator";
            Size = new Size(850, 680);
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
                Text = "AI-Powered Learning System",
                Location = new Point(35, 65),
                AutoSize = true,
                ForeColor = Color.White
            };

            header.Controls.Add(title);
            header.Controls.Add(subtitle);

            Label welcome = new Label()
            {
                Text = "Welcome to your Learning Dashboard!",
                Location = new Point(55, 125),
                AutoSize = true,
                Font = new Font("Segoe UI", 17, FontStyle.Bold)
            };

            lblFile = new Label()
            {
                Text = "No document uploaded",
                Location = new Point(60, 185),
                Size = new Size(700, 30)
            };

            Label lblDifficulty = new Label()
            {
                Text = "Select Difficulty:",
                Location = new Point(60, 225),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            cmbDifficulty = new ComboBox()
            {
                Name = "cmbDifficulty",
                Location = new Point(60, 250),
                Size = new Size(300, 35),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbDifficulty.Items.AddRange(
                new object[] { "Easy", "Medium", "Hard" });

            cmbDifficulty.SelectedIndex = 0;

            Label lblQuestionCount = new Label()
            {
                Text = "Number of Questions:",
                Location = new Point(430, 225),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            numQuestions = new NumericUpDown()
            {
                Name = "numQuestions",
                Location = new Point(430, 250),
                Size = new Size(150, 35),
                Minimum = 5,
                Maximum = 20,
                Value = 10
            };

            lblTotal = new Label()
            {
                Text = "Generated Questions: 0",
                Location = new Point(60, 305),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            lblStatus = new Label()
            {
                Name = "lblAIStatus",
                Text = "AI is ready. Upload your handout.",
                Location = new Point(60, 340),
                Size = new Size(700, 30),
                ForeColor = Color.Green
            };

            Button btnUpload = MakeButton(
                "UPLOAD FILE", 60, 395);

            btnGenerateAI = MakeButton(
                "GENERATE AI QUIZ", 430, 395);

            Button btnStudy = MakeButton(
                "STUDY MODE", 60, 485);

            Button btnQuiz = MakeButton(
                "TAKE QUIZ", 430, 485);

            Button btnExit = MakeButton(
                "EXIT", 255, 565);

            btnUpload.Click += UploadFile;

            btnGenerateAI.Click += GenerateAIQuiz;

            btnStudy.Click += (s, e) =>
            {
                if (questions.Count == 0)
                {
                    MessageBox.Show(
                        "Generate an AI quiz first.");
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
                        "Generate an AI quiz first.");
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
                header,
                welcome,
                lblFile,
                lblDifficulty,
                cmbDifficulty,
                lblQuestionCount,
                numQuestions,
                lblTotal,
                lblStatus,
                btnUpload,
                btnGenerateAI,
                btnStudy,
                btnQuiz,
                btnExit
            });
        }

        private Button MakeButton(string text, int x, int y)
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

        private void UploadFile(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter =
                    "Supported Files|*.pdf;*.docx;*.txt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string loaded =
                            DocumentReader.ReadFile(dialog.FileName);

                        if (string.IsNullOrWhiteSpace(loaded))
                        {
                            MessageBox.Show(
                                "No readable text found in this document.");
                            return;
                        }

                        documentText = loaded;
                        questions.Clear();

                        lblFile.Text =
                            "Uploaded: " +
                            Path.GetFileName(dialog.FileName);

                        lblTotal.Text = "Generated Questions: 0";

                        lblStatus.Text =
                            "Document uploaded successfully!";

                        MessageBox.Show(
                            "File uploaded successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ex.Message,
                            "Upload Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void GenerateAIQuiz(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(documentText))
            {
                MessageBox.Show("Please upload a document first.");
                return;
            }

            try
            {
                btnGenerateAI.Enabled = false;
                btnGenerateAI.Text = "GENERATING...";
                lblStatus.Text = "AI is analyzing your document...";

                AIQuizService ai = new AIQuizService();

                List<QuizQuestion> generated =
                    await ai.GenerateQuizAsync(
                        documentText,
                        (int)numQuestions.Value,
                        cmbDifficulty.SelectedItem.ToString()
                    );

                if (generated == null || generated.Count == 0)
                {
                    throw new Exception(
                        "The AI did not generate any valid questions.");
                }

                questions = generated;

                lblTotal.Text =
                    "Generated Questions: " + questions.Count;

                lblStatus.Text =
                    "AI quiz generated successfully!";

                MessageBox.Show(
                    questions.Count + " AI questions generated!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "AI quiz generation failed.";

                MessageBox.Show(
                    ex.Message,
                    "AI Generation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerateAI.Enabled = true;
                btnGenerateAI.Text = "GENERATE AI QUIZ";
            }
        }
    }
}
