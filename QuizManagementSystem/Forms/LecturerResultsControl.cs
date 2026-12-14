using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuizMaster.Helpers;
using QuizMaster.Models;
using QuizMaster.Services;

namespace QuizMaster.Forms
{
    public partial class LecturerResultsControl : UserControl
    {
        private bool refreshing;
        private List<AttemptDto> _attempts = new List<AttemptDto>();

        public LecturerResultsControl()
        {
            InitializeComponent();
        }

        private async void LecturerResultsControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            await LoadDataAsync();
            RefreshList();
        }

        private async Task LoadDataAsync()
        {
            refreshing = true;
            cmbQuiz.Items.Clear();
            cmbQuiz.Items.Add("All Quizzes");

            try
            {
                var quizzes = await Session.Api.GetQuizzesAsync();
                foreach (Quiz q in quizzes)
                {
                    cmbQuiz.Items.Add(q);
                }
                _attempts = await Session.Api.GetAttemptsAsync();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            var filtered = new List<AttemptDto>();
            foreach (AttemptDto a in _attempts)
            {
                if (selectedQuiz != null && a.QuizId != selectedQuiz.Id) continue;

                string studentText = string.IsNullOrEmpty(a.StudentSchoolId)
                    ? a.StudentName
                    : a.StudentName + " (" + a.StudentSchoolId + ")";
                string quizTitle = a.QuizTitle;

                if (search != "" &&
                    !studentText.ToLower().Contains(search) &&
                    !quizTitle.ToLower().Contains(search))
                {
                    continue;
                }

                filtered.Add(a);
                bool passed = a.Passed;

                var item = new ListViewItem(studentText);
                item.SubItems.Add(quizTitle);
                item.SubItems.Add(a.Score + " / " + a.TotalMarks);
                item.SubItems.Add(a.Percentage + "%");
                item.SubItems.Add(passed ? "Passed" : "Failed");
                item.SubItems.Add(a.SubmittedAt.HasValue ? a.SubmittedAt.Value.ToString("dd MMM yyyy HH:mm") : "-");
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
                int passedCount = filtered.Count(a => a.Passed);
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
            AttemptDto attempt = (AttemptDto)lvResults.SelectedItems[0].Tag;
            using (var r = new ResultsForm(attempt))
            {
                r.ShowDialog(this);
            }
        }
    }
}
