using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuizMaster.Helpers;
using QuizMaster.Models;
using QuizMaster.Services;

namespace QuizMaster.Forms
{
    public partial class LecturerDashboardControl : UserControl
    {
        public LecturerDashboardControl()
        {
            InitializeComponent();
        }

        private async void LecturerDashboardControl_Load(object sender, EventArgs e)
        {
            if (DesignMode || Session.CurrentUser == null) return;

            var me = Session.CurrentUser;
            lblHello.Text = "Hello, " + me.FullName + "!";

            try
            {
                var allQuizzes = await Session.Api.GetQuizzesAsync();
                var myQuizzes = allQuizzes
                    .Where(q => q.CreatedByLecturerId == me.Id || q.CreatedByLecturerId == 0)
                    .ToList();

                int draft = myQuizzes.Count(q => q.Status == QuizStatus.Draft);
                int published = myQuizzes.Count(q => q.Status == QuizStatus.Published && q.AvailableUntil.Date >= DateTime.Today);
                int closed = myQuizzes.Count(q => q.Status == QuizStatus.Published && q.AvailableUntil.Date < DateTime.Today);

                lblQuizCounts.Text = "Total: " + myQuizzes.Count
                    + "   |   Published: " + published
                    + "\nDraft: " + draft
                    + "   |   Closed: " + closed;

                var quizIds = myQuizzes.Select(q => q.Id).ToList();
                var allAttempts = await Session.Api.GetAttemptsAsync();
                var attempts = allAttempts
                    .Where(a => a.SubmittedAt != null && quizIds.Contains(a.QuizId))
                    .ToList();

                if (attempts.Count == 0)
                {
                    lblAttemptStats.Text = "Attempts: 0   |   Passed: 0\nAverage Score: -";
                }
                else
                {
                    int passed = attempts.Count(a => a.Passed);
                    double passRate = Math.Round(passed * 100.0 / attempts.Count, 1);
                    double avg = Math.Round(attempts.Average(a => a.Percentage), 1);
                    lblAttemptStats.Text = "Attempts: " + attempts.Count
                        + "   |   Passed: " + passed + " (" + passRate + "%)\nAverage Score: " + avg + "%";
                }

                lvQuizzes.Items.Clear();
                foreach (Quiz q in myQuizzes)
                {
                    string status = q.Status == QuizStatus.Draft
                        ? "Draft"
                        : (q.AvailableUntil.Date < DateTime.Today ? "Closed" : "Published");

                    var qAttempts = attempts.Where(a => a.QuizId == q.Id).ToList();
                    string passText = qAttempts.Count == 0
                        ? "-"
                        : Math.Round(qAttempts.Count(a => a.Passed) * 100.0 / qAttempts.Count, 1) + "%";
                    string avgText = qAttempts.Count == 0
                        ? "-"
                        : Math.Round(qAttempts.Average(a => a.Percentage), 1) + "%";

                    var item = new ListViewItem(q.Title);
                    item.SubItems.Add(status);
                    item.SubItems.Add(q.Questions.Count.ToString());
                    item.SubItems.Add(qAttempts.Count.ToString());
                    item.SubItems.Add(passText);
                    item.SubItems.Add(avgText);
                    item.UseItemStyleForSubItems = false;
                    item.SubItems[1].ForeColor = status == "Published" ? Theme.Leaf
                        : status == "Closed" ? Theme.Brick : Color.FromArgb(122, 79, 0);
                    lvQuizzes.Items.Add(item);
                }
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
