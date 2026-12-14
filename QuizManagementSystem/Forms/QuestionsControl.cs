using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuizMaster.Helpers;
using QuizMaster.Models;
using QuizMaster.Services;
using System.Threading.Tasks;

namespace QuizMaster.Forms
{
    public partial class QuestionsControl : UserControl
    {
        private readonly Quiz initialQuiz;
        private List<Quiz> _quizzes = new List<Quiz>();
        private Quiz selectedQuiz;
        private Question current;
        private bool refreshing;
        private RadioButton[] optionRadios;
        private TextBox[] optionBoxes;

        public QuestionsControl() : this(null) { }

        public QuestionsControl(Quiz quiz)
        {
            InitializeComponent();
            initialQuiz = quiz;
            optionRadios = new[] { rbOpt1, rbOpt2, rbOpt3, rbOpt4 };
            optionBoxes = new[] { txtOpt1, txtOpt2, txtOpt3, txtOpt4 };
        }

        private async void QuestionsControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            await LoadQuizzesAsync();
        }

        private async Task LoadQuizzesAsync()
        {
            refreshing = true;
            cmbQuiz.Items.Clear();
            cmbQuiz.DisplayMember = "Title";

            try
            {
                _quizzes = await Session.Api.GetQuizzesAsync();
                foreach (Quiz q in _quizzes)
                {
                    cmbQuiz.Items.Add(q);
                }

                if (cmbQuiz.Items.Count > 0)
                {
                    int targetId = selectedQuiz != null ? selectedQuiz.Id : (initialQuiz != null ? initialQuiz.Id : 0);
                    int idx = targetId > 0 ? _quizzes.FindIndex(q => q.Id == targetId) : 0;
                    cmbQuiz.SelectedIndex = idx >= 0 ? idx : 0;
                    selectedQuiz = (Quiz)cmbQuiz.SelectedItem;
                }
            }
            catch (ApiException ex)
            {
                ShowMessage(ex.Message, false);
            }
            finally
            {
                refreshing = false;
            }

            ClearForm();
            RefreshList();
        }

        private void cmbQuiz_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (refreshing) return;
            selectedQuiz = cmbQuiz.SelectedItem as Quiz;
            ClearForm();
            RefreshList();
            ShowMessage("", true);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void RefreshList()
        {
            refreshing = true;
            lvQuestions.Items.Clear();
            if (selectedQuiz == null)
            {
                refreshing = false;
                return;
            }

            string search = txtSearch.Text.Trim().ToLower();
            int n = 1;
            foreach (Question q in selectedQuiz.Questions)
            {
                if (search != "" && !q.Text.ToLower().Contains(search))
                {
                    n++;
                    continue;
                }

                Option correct = q.Options.FirstOrDefault(o => o.IsCorrect);
                var item = new ListViewItem(n.ToString());
                item.SubItems.Add(q.Text);
                item.SubItems.Add(q.Marks.ToString());
                item.SubItems.Add(q.Options.Count.ToString());
                item.SubItems.Add(correct == null ? "-" : correct.Text);
                item.Tag = q;
                lvQuestions.Items.Add(item);
                if (q == current) item.Selected = true;
                n++;
            }
            refreshing = false;
        }

        private void lvQuestions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (refreshing || lvQuestions.SelectedItems.Count == 0) return;
            current = (Question)lvQuestions.SelectedItems[0].Tag;
            txtQuestion.Text = current.Text;
            numMarks.Value = Math.Max(numMarks.Minimum, Math.Min(numMarks.Maximum, current.Marks));

            for (int i = 0; i < 4; i++)
            {
                if (i < current.Options.Count)
                {
                    optionBoxes[i].Text = current.Options[i].Text;
                    optionRadios[i].Checked = current.Options[i].IsCorrect;
                }
                else
                {
                    optionBoxes[i].Clear();
                    optionRadios[i].Checked = false;
                }
            }
            ShowMessage("", true);
        }

        private void ClearForm()
        {
            current = null;
            lvQuestions.SelectedItems.Clear();
            txtQuestion.Clear();
            numMarks.Value = 1;
            for (int i = 0; i < 4; i++)
            {
                optionBoxes[i].Clear();
                optionRadios[i].Checked = false;
            }
            rbOpt1.Checked = true;
        }

        private void ShowMessage(string text, bool ok)
        {
            lblMessage.ForeColor = ok ? Theme.Leaf : Theme.Brick;
            lblMessage.Text = text;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            ShowMessage("", true);
            txtQuestion.Focus();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedQuiz == null)
            {
                ShowMessage("Create or select a quiz first.", false);
                return;
            }

            string qText = txtQuestion.Text.Trim();
            if (qText == "")
            {
                ShowMessage("Enter the question text.", false);
                txtQuestion.Focus();
                return;
            }

            int marks = (int)numMarks.Value;
            if (marks <= 0)
            {
                ShowMessage("Marks must be at least 1.", false);
                numMarks.Focus();
                return;
            }

            var builtOptions = new List<SaveOptionRequest>();
            int correctCount = 0;
            for (int i = 0; i < 4; i++)
            {
                string optText = optionBoxes[i].Text.Trim();
                bool isChecked = optionRadios[i].Checked;
                if (optText == "")
                {
                    if (isChecked)
                    {
                        ShowMessage("The selected correct option cannot be empty.", false);
                        optionBoxes[i].Focus();
                        return;
                    }
                    continue;
                }
                if (isChecked) correctCount++;
                builtOptions.Add(new SaveOptionRequest
                {
                    Text = optText,
                    IsCorrect = isChecked
                });
            }

            if (builtOptions.Count < 2)
            {
                ShowMessage("Provide at least 2 non-empty options.", false);
                return;
            }

            if (correctCount != 1)
            {
                ShowMessage("Select exactly 1 correct answer.", false);
                return;
            }

            bool isNew = (current == null);
            var request = new SaveQuestionRequest
            {
                Text = qText,
                Marks = marks,
                Options = builtOptions,
                ActorUserId = Session.CurrentUser != null ? Session.CurrentUser.Id : (int?)null
            };

            btnSave.Enabled = false;
            try
            {
                Question saved = isNew
                    ? await Session.Api.AddQuestionAsync(selectedQuiz.Id, request)
                    : await Session.Api.UpdateQuestionAsync(selectedQuiz.Id, current.Id, request);

                current = saved;
                await LoadQuizzesAsync();
                ShowMessage(isNew ? "Question added." : "Question updated.", true);
            }
            catch (ApiException ex)
            {
                ShowMessage(ex.Message, false);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedQuiz == null || current == null)
            {
                ShowMessage("Select a question to delete.", false);
                return;
            }
            if (selectedQuiz.Status == QuizStatus.Published && selectedQuiz.Questions.Count <= 1)
            {
                ShowMessage("A published quiz must keep at least 1 question.", false);
                return;
            }

            var answer = MessageBox.Show("Delete this question?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            btnDelete.Enabled = false;
            try
            {
                int? actorId = Session.CurrentUser != null ? Session.CurrentUser.Id : (int?)null;
                await Session.Api.DeleteQuestionAsync(selectedQuiz.Id, current.Id, actorId);
                ClearForm();
                await LoadQuizzesAsync();
                ShowMessage("Question deleted.", true);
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
    }
}
