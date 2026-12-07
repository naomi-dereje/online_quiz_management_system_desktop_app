using System;
using System.Linq;
using System.Windows.Forms;
using QuizMaster.Models;
using QuizMaster.Services;

namespace QuizMaster.Forms
{
    public partial class LecturerStudentsControl : UserControl
    {
        public LecturerStudentsControl()
        {
            InitializeComponent();
        }

        private void LecturerStudentsControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            RefreshList();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void RefreshList()
        {
            lvStudents.Items.Clear();
            string search = txtSearch.Text.Trim().ToLower();

            var students = DataStore.Users
                .Where(u => u.Role == Role.Student)
                .OrderBy(u => u.FullName)
                .ToList();

            int shown = 0;
            int participants = 0;

            foreach (User s in students)
            {
                if (search != "" &&
                    !s.FullName.ToLower().Contains(search) &&
                    !s.SchoolId.ToLower().Contains(search) &&
                    !s.Email.ToLower().Contains(search))
                {
                    continue;
                }

                shown++;
                var mine = DataStore.Attempts
                    .Where(a => a.StudentId == s.Id && a.SubmittedAt != null)
                    .OrderByDescending(a => a.SubmittedAt)
                    .ToList();

                if (mine.Count > 0) participants++;
                int passed = mine.Count(a => QuizRules.Passed(a.Percentage));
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
