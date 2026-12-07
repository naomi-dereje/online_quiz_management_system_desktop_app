using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuizMaster.Helpers;
using QuizMaster.Models;
using QuizMaster.Services;

namespace QuizMaster.Forms
{
    public partial class LecturerResultsControl : UserControl
    {
        private bool refreshing;

        public LecturerResultsControl()
        {
            InitializeComponent();
        }

        private void LecturerResultsControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            LoadQuizzes();
            RefreshList();
        }

        private void LoadQuizzes()
        {
            refreshing = true;
            cmbQuiz.Items.Clear();
            cmbQuiz.Items.Add("All Quizzes");
            foreach (Quiz q in DataStore.Quizzes)
            {
                cmbQuiz.Items.Add(q);
            }
            cmbQuiz.DisplayMember = "Title";
            cmbQuiz.SelectedIndex = 0;
            refreshing = false;
        }

        private void cmbQuiz_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (refreshing) return;
            RefreshList();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void RefreshList()
        {
            lvResults.Items.Clear();
            Quiz selectedQuiz = cmbQuiz.SelectedItem as Quiz;
            string search = txtSearch.Text.Trim().ToLower();

            var filtered = new List<Attempt>();
            foreach (Attempt a in DataStore.Attempts
                .Where(x => x.SubmittedAt != null)
                .OrderByDescending(x => x.SubmittedAt))
            {
                if (selectedQuiz != null && a.QuizId != selectedQuiz.Id) continue;

                User student = DataStore.Users.FirstOrDefault(u => u.Id == a.StudentId);
                Quiz quiz = DataStore.Quizzes.FirstOrDefault(q => q.Id == a.QuizId);

                string studentText = student == null
                    ? "Student #" + a.StudentId
                    : student.FullName + " (" + student.SchoolId + ")";
                string quizTitle = quiz == null ? "(deleted quiz)" : quiz.Title;

                if (search != "" &&
                    !studentText.ToLower().Contains(search) &&
                    !quizTitle.ToLower().Contains(search))
                {
                    continue;
                }

                filtered.Add(a);
                int total = quiz == null ? 0 : QuizRules.TotalMarks(quiz);
                bool passed = QuizRules.Passed(a.Percentage);

                var item = new ListViewItem(studentText);
                item.SubItems.Add(quizTitle);
                item.SubItems.Add(a.Score + " / " + total);
                item.SubItems.Add(a.Percentage + "%");
                item.SubItems.Add(passed ? "Passed" : "Failed");
                item.SubItems.Add(a.SubmittedAt.Value.ToString("dd MMM yyyy HH:mm"));
                item.UseItemStyleForSubItems = false;
                item.SubItems[4].ForeColor = passed ? Theme.Leaf : Theme.Brick;
                item.Tag = a;
                lvResults.Items.Add(item);
            }

            if (filtered.Count == 0)
            {
                lblSummary.Text = "Attempts: 0  |  Passed: 0 (0%)  |  Average: -";
            }
            else
            {
                int passedCount = filtered.Count(a => QuizRules.Passed(a.Percentage));
                double passRate = Math.Round(passedCount * 100.0 / filtered.Count, 1);
                double avg = Math.Round(filtered.Average(a => a.Percentage), 1);
                lblSummary.Text = "Attempts: " + filtered.Count
                    + "  |  Passed: " + passedCount + " (" + passRate + "%)"
                    + "  |  Average: " + avg + "%";
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (lvResults.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select an attempt first.", "Results");
                return;
            }
            Attempt attempt = (Attempt)lvResults.SelectedItems[0].Tag;
            Quiz quiz = DataStore.Quizzes.FirstOrDefault(q => q.Id == attempt.QuizId);
            if (quiz == null)
            {
                MessageBox.Show("This quiz no longer exists.", "Results");
                return;
            }
            using (var r = new ResultsForm(attempt, quiz))
            {
                r.ShowDialog(this);
            }
        }
    }
}
