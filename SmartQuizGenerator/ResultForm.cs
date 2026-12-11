
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartQuizGenerator
{
    public partial class ResultForm : Form
    {
        public ResultForm(
            int score,
            int totalQuestions,
            double percentage,
            string remark)
        {
            InitializeResultForm(
                score,
                totalQuestions,
                percentage,
                remark
            );
        }

        private void InitializeResultForm(
            int score,
            int totalQuestions,
            double percentage,
            string remark)
        {
            Text = "Smart Quiz - Results";
            Size = new Size(750, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 252);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Panel header = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Color.FromArgb(45, 85, 190)
            };

            Label title = new Label()
            {
                Text = "QUIZ RESULTS",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            header.Controls.Add(title);

            Label completed = new Label()
            {
                Text = "EXAMINATION COMPLETED!",
                Location = new Point(50, 165),
                Size = new Size(650, 40),
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label scoreLabel = new Label()
            {
                Text = score + " / " + totalQuestions,
                Location = new Point(50, 225),
                Size = new Size(650, 80),
                Font = new Font("Segoe UI", 38, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 85, 190),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label percentageLabel = new Label()
            {
                Text = "Your Percentage: " +
                       percentage.ToString("F1") + "%",
                Location = new Point(50, 320),
                Size = new Size(650, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            ProgressBar progress = new ProgressBar()
            {
                Location = new Point(100, 375),
                Size = new Size(550, 25),
                Minimum = 0,
                Maximum = 100,
                Value = Math.Max(0, Math.Min(100,
                    (int)Math.Round(percentage)))
            };

            Label remarkLabel = new Label()
            {
                Text = remark,
                Location = new Point(50, 420),
                Size = new Size(650, 45),
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 150, 100),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnFinish = new Button()
            {
                Text = "BACK TO DASHBOARD",
                Location = new Point(225, 490),
                Size = new Size(300, 50),
                BackColor = Color.FromArgb(45, 85, 190),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnFinish.FlatAppearance.BorderSize = 0;

            btnFinish.Click += (sender, e) =>
            {
                Close();
            };

            Controls.AddRange(new Control[]
            {
                completed,
                scoreLabel,
                percentageLabel,
                progress,
                remarkLabel,
                btnFinish
            });

            Controls.Add(header);
        }
    }
}
