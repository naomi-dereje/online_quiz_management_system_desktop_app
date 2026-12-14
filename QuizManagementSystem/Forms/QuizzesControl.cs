using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuizMaster.Helpers;
using QuizMaster.Models;
using QuizMaster.Services;

namespace QuizMaster.Forms
{
    public partial class QuizzesControl : UserControl
    {
        private Quiz current;
        private List<Quiz> _quizzes = new List<Quiz>();
        private bool refreshing;
        public QuizzesControl()
        {
            InitializeComponent();
        }

        private async void QuizzesControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            cmbDepartment.Items.Clear();
            cmbDepartment.Items.AddRange(DataStore.Departments);
            cmbStatus.SelectedIndex = 0;
            ClearForm();
            await LoadQuizzesAsync();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lvQuizzes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (refreshing || lvQuizzes.SelectedItems.Count == 0) return;
            current = (Quiz)lvQuizzes.SelectedItems[0].Tag;
            txtTitle.Text = current.Title;
            numDuration.Value = current.DurationMinutes;
            dtFrom.Value = current.AvailableFrom;
            dtUntil.Value = current.AvailableUntil;
            cmbDepartment.SelectedItem = current.Department;
            numYear.Value = Math.Max(numYear.Minimum, Math.Min(numYear.Maximum, current.AcademicYear));
            numSemester.Value = Math.Max(numSemester.Minimum, Math.Min(numSemester.Maximum, current.Semester));
            ShowMessage("", true);
        }
        private string GetStatus(Quiz q)
        {
            if (q.Status == QuizStatus.Draft) return "Draft";
            return q.AvailableUntil.Date < DateTime.Today ? "Closed" : "Published";
        }

        private void ShowMessage(string text, bool ok)
        {
            lblMessage.ForeColor = ok ? Theme.Leaf : Theme.Brick;
            lblMessage.Text = text;
        }

        private async Task LoadQuizzesAsync()
        {
            try
            {
                _quizzes = await Session.Api.GetQuizzesAsync();
                if (current != null)
                {
                    current = _quizzes.FirstOrDefault(q => q.Id == current.Id);
                }
                RefreshList();
            }
            catch (ApiException ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        private void RefreshList()
        {
            refreshing = true;
            lvQuizzes.Items.Clear();
            string search = txtSearch.Text.Trim().ToLower();
            string filter = cmbStatus.Text;

            foreach (Quiz q in _quizzes)
            {
                string status = GetStatus(q);
                if (search != "" && !q.Title.ToLower().Contains(search)) continue;
                if (filter != "" && filter != "All" && status != filter) continue;

                var item = new ListViewItem(q.Title);
                item.SubItems.Add(q.DurationMinutes + " min");
                item.SubItems.Add(q.Questions.Count.ToString());
                item.SubItems.Add(q.AvailableFrom.ToString("dd MMM") + " – " + q.AvailableUntil.ToString("dd MMM yyyy"));
                item.SubItems.Add((string.IsNullOrEmpty(q.Department) ? "-" : q.Department) + " (Y" + q.AcademicYear + " S" + q.Semester + ")");
                item.SubItems.Add(status);
                item.UseItemStyleForSubItems = false;
                item.SubItems[5].ForeColor = status == "Published" ? Theme.Leaf
                    : status == "Closed" ? Theme.Brick : Color.FromArgb(122, 79, 0);
                item.Tag = q;
                lvQuizzes.Items.Add(item);
                if (current != null && q.Id == current.Id) item.Selected = true;
            }
            refreshing = false;
        }

        private void ClearForm()
        {
            current = null;
            lvQuizzes.SelectedItems.Clear();
            txtTitle.Clear();
            numDuration.Value = 30;
            dtFrom.Value = DateTime.Today;
            dtUntil.Value = DateTime.Today.AddDays(14);
            if (cmbDepartment.Items.Count > 0) cmbDepartment.SelectedIndex = 0;
            numYear.Value = 1;
            numSemester.Value = 1;
        }

        private async Task SaveQuizAsync(QuizStatus status)
        {
            string title = txtTitle.Text.Trim();
            if (title == "")
            {
                ShowMessage("Enter a quiz title.", false);
                txtTitle.Focus();
                return;
            }
            if (dtUntil.Value.Date < dtFrom.Value.Date)
            {
                ShowMessage("The end date must not be before the start date.", false);
                return;
            }
            if (cmbDepartment.SelectedItem == null)
            {
                ShowMessage("Select a department for this quiz.", false);
                return;
            }
            if (status == QuizStatus.Published && (current == null || current.Questions.Count == 0))
            {
                ShowMessage("Add at least one question before publishing.", false);
                return;
            }

            bool isNew = (current == null);
            var request = new SaveQuizRequest
            {
                CreatedByLecturerId = Session.CurrentUser != null ? Session.CurrentUser.Id : 0,
                Title = title,
                Description = current != null ? current.Description : "",
                DurationMinutes = (int)numDuration.Value,
                AvailableFrom = dtFrom.Value.Date,
                AvailableUntil = dtUntil.Value.Date,
                Department = cmbDepartment.SelectedItem.ToString(),
                AcademicYear = (int)numYear.Value,
                Semester = (int)numSemester.Value,
                Status = status
            };

            btnSaveDraft.Enabled = false;
            btnPublish.Enabled = false;
            try
            {
                if (isNew)
                {
                    current = await Session.Api.CreateQuizAsync(request);
                }
                else
                {
                    current = await Session.Api.UpdateQuizAsync(current.Id, request);
                }

                await LoadQuizzesAsync();
                ShowMessage(isNew ? "Quiz created." : "Quiz saved.", true);
            }
            catch (ApiException ex)
            {
                ShowMessage(ex.Message, false);
            }
            finally
            {
                btnSaveDraft.Enabled = true;
                btnPublish.Enabled = true;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            ShowMessage("", true);
            txtTitle.Focus();
        }

        private async void btnSaveDraft_Click(object sender, EventArgs e)
        {
            await SaveQuizAsync(QuizStatus.Draft);
        }

        private async void btnPublish_Click(object sender, EventArgs e)
        {
            await SaveQuizAsync(QuizStatus.Published);
        }

        private void btnManage_Click(object sender, EventArgs e)
        {
            if (current == null)
            {
                ShowMessage("Select or save a quiz first.", false);
                return;
            }
            var main = FindForm() as LecturerMainForm;
            if (main != null)
            {
                main.OpenQuestions(current);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (current == null)
            {
                ShowMessage("Select a quiz to delete.", false);
                return;
            }
            var answer = MessageBox.Show("Delete \"" + current.Title + "\"?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            btnDelete.Enabled = false;
            try
            {
                int? actorId = Session.CurrentUser != null ? Session.CurrentUser.Id : (int?)null;
                await Session.Api.DeleteQuizAsync(current.Id, actorId);
                ClearForm();
                await LoadQuizzesAsync();
                ShowMessage("Quiz deleted.", true);
            }
            catch (ApiException ex)
            {
                ShowMessage(ex.Message, false);
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshList();
        }
    }
}
