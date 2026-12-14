using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuizMaster.Helpers;
using QuizMaster.Models;
using QuizMaster.Services;

namespace QuizMaster.Forms
{
    public partial class ResultsForm : Form
    {
        private AttemptDto attempt;

        public ResultsForm()
        {
            InitializeComponent();
            btnClose.Click += (s, e) => Close();
            btnView.Click += async (s, e) => await ShowAnswersAsync();
        }

        public ResultsForm(AttemptDto a) : this()
        {
            attempt = a;
            bool passed = a.Passed;
            TimeSpan took = a.SubmittedAt.HasValue ? (a.SubmittedAt.Value - a.StartedAt) : TimeSpan.Zero;
            lblQuiz.Text = a.QuizTitle;
            lblPercent.Text = a.Percentage + "%";
            lblPercent.ForeColor = passed ? Theme.Leaf : Theme.Brick;
            lblScore.Text = "Score: " + a.Score + " / " + a.TotalMarks + " marks\nTime taken: "
                + (int)took.TotalMinutes + " min " + took.Seconds + " s";
            lblStatus.Text = passed ? "PASSED" : "FAILED";
            lblStatus.BackColor = passed ? Theme.Leaf : Theme.Brick;
        }

        private async Task ShowAnswersAsync()
        {
            if (attempt == null) return;

            btnView.Enabled = false;
            AttemptReviewDto review;
            try
            {
                review = await Session.Api.GetAttemptReviewAsync(attempt.Id);
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnView.Enabled = true;
                return;
            }
            btnView.Enabled = true;

            var f = new Form
            {
                Text = "Your answers – " + attempt.QuizTitle,
                ClientSize = new Size(760, 380),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Theme.Chalk,
                Font = new Font("Segoe UI", 10)
            };
            var lv = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BackColor = Color.White,
                Dock = DockStyle.Fill
            };
            lv.Columns.Add("#", 36);
            lv.Columns.Add("Question", 300);
            lv.Columns.Add("Your answer", 160);
            lv.Columns.Add("Correct answer", 160);
            lv.Columns.Add("Result", 70);
            f.Controls.Add(lv);

            int n = 1;
            foreach (AnswerReviewItemDto ans in review.Answers)
            {
                var item = new ListViewItem(n.ToString());
                item.SubItems.Add(ans.QuestionText);
                item.SubItems.Add(ans.SelectedOptionText);
                item.SubItems.Add(ans.CorrectOptionText);
                item.SubItems.Add(ans.IsCorrect ? "Correct" : "Wrong");
                item.UseItemStyleForSubItems = false;
                item.SubItems[4].ForeColor = ans.IsCorrect ? Theme.Leaf : Theme.Brick;
                lv.Items.Add(item);
                n++;
            }
            f.ShowDialog(this);
            f.Dispose();
        }
    }
}
