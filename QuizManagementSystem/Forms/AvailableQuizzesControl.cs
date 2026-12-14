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
    public partial class AvailableQuizzesControl : UserControl
    {
        private List<StudentQuizDto> _quizzes = new List<StudentQuizDto>();

        public AvailableQuizzesControl()
        {
            InitializeComponent();
            Load += async (s, e) => { if (!DesignMode) await RefreshListAsync(); };
            txtSearch.TextChanged += (s, e) => RenderList();
            btnStart.Click += async (s, e) => await StartSelectedAsync();
            lv.DoubleClick += async (s, e) => await StartSelectedAsync();
        }

        private void Msg(string text, bool ok)
        {
            lblMessage.ForeColor = ok ? Theme.Leaf : Theme.Brick;
            lblMessage.Text = text;
        }

        private async Task RefreshListAsync()
        {
            lv.Items.Clear();
            User me = Session.CurrentUser;
            if (me == null) return;

            if (me.ApprovalStatus != ApprovalStatus.Approved)
            {
                Msg("Your account is " + me.ApprovalStatus + ". You cannot access exams until approved by the Department Head.", false);
                return;
            }
            if (string.IsNullOrWhiteSpace(me.Department) || me.AcademicYear < 1 || me.Semester < 1)
            {
                Msg("Your department, academic year, and semester have not been assigned yet.", false);
                return;
            }

            try
            {
                _quizzes = await Session.Api.GetAvailableQuizzesAsync(me.Id);
                Msg("", true);
                RenderList();
            }
            catch (ApiException ex)
            {
                Msg(ex.Message, false);
            }
        }

        private void RenderList()
        {
            lv.Items.Clear();
            string search = txtSearch.Text.Trim().ToLower();

            foreach (StudentQuizDto q in _quizzes)
            {
                if (search != "" && !q.Title.ToLower().Contains(search)) continue;

                var item = new ListViewItem(q.Title);
                item.SubItems.Add(q.QuestionCount.ToString());
                item.SubItems.Add(q.DurationMinutes + " min");
                item.SubItems.Add(q.AvailableUntil.ToString("dd MMM yyyy"));
                item.SubItems.Add(q.AlreadyCompleted ? "Completed" : "Ready");
                item.UseItemStyleForSubItems = false;
                item.SubItems[4].ForeColor = q.AlreadyCompleted ? Theme.Slate : Theme.Leaf;
                item.Tag = q;
                lv.Items.Add(item);
            }
        }

        private async Task StartSelectedAsync()
        {
            if (lv.SelectedItems.Count == 0) { Msg("Select a quiz first.", false); return; }
            StudentQuizDto selected = (StudentQuizDto)lv.SelectedItems[0].Tag;
            if (selected.AlreadyCompleted)
            {
                Msg("You have already taken this quiz.", false);
                return;
            }

            StudentQuizDto fullQuiz;
            try
            {
                fullQuiz = await Session.Api.GetQuizForStudentAsync(selected.Id, Session.CurrentUser.Id);
            }
            catch (ApiException ex)
            {
                Msg(ex.Message, false);
                await RefreshListAsync();
                return;
            }

            var ok = MessageBox.Show(fullQuiz.Title + "\n" + fullQuiz.Questions.Count + " questions, " + fullQuiz.DurationMinutes
                + " minutes.\nThe quiz is submitted automatically when time is up.\n\nStart now?",
                "Start quiz", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;

            using (var f = new TakeQuizForm(fullQuiz))
            {
                f.ShowDialog();
                if (f.Result != null)
                {
                    using (var r = new ResultsForm(f.Result)) r.ShowDialog();
                }
            }
            await RefreshListAsync();
        }
    }
}
