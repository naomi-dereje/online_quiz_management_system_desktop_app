using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuizMaster.Models;
using QuizMaster.Services;

namespace QuizMaster.Forms
{
    public partial class LecturerStudentsControl : UserControl
    {
        private List<User> _students = new List<User>();
        private List<AttemptDto> _attempts = new List<AttemptDto>();

        public LecturerStudentsControl()
        {
            InitializeComponent();
        }

        private async void LecturerStudentsControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            await LoadDataAsync();
            RefreshList();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                _students = await Session.Api.GetUsersAsync(Role.Student);
                _attempts = await Session.Api.GetAttemptsAsync();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void RefreshList()
        {
            lvStudents.Items.Clear();
            string search = txtSearch.Text.Trim().ToLower();

            int shown = 0;
            int participants = 0;

            foreach (User s in _students)
            {
                if (search != "" &&
                    !s.FullName.ToLower().Contains(search) &&
                    !s.SchoolId.ToLower().Contains(search) &&
                    !s.Email.ToLower().Contains(search))
                {
                    continue;
                }

                shown++;
                var mine = _attempts
                    .Where(a => a.StudentId == s.Id && a.SubmittedAt != null)
                    .OrderByDescending(a => a.SubmittedAt)
                    .ToList();

                if (mine.Count > 0) participants++;
                int passed = mine.Count(a => a.Passed);
                string avgText = mine.Count == 0 ? "-" : Math.Round(mine.Average(a => a.Percentage), 1) + "%";
                string lastText = mine.Count == 0 ? "-" : mine[0].SubmittedAt.Value.ToString("dd MMM yyyy");

                var item = new ListViewItem(s.SchoolId);
                item.SubItems.Add(s.FullName);
                item.SubItems.Add(s.Email);
                item.SubItems.Add(mine.Count.ToString());
                item.SubItems.Add(passed.ToString());
                item.SubItems.Add(avgText);
                item.SubItems.Add(lastText);
                lvStudents.Items.Add(item);
            }

            lblSummary.Text = "Students: " + shown + "   |   With Attempts: " + participants;
        }
    }
}
