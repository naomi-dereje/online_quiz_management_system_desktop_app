using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuizMaster.Helpers;
using QuizMaster.Models;
using QuizMaster.Services;

namespace QuizMaster.Forms
{
    public partial class MyResultsControl : UserControl
    {
        private List<AttemptDto> _attempts = new List<AttemptDto>();

        public MyResultsControl()
        {
            InitializeComponent();
            Load += async (s, e) => { if (!DesignMode) await RefreshListAsync(); };
            txtSearch.TextChanged += (s, e) => RenderList();
        }

        private async Task RefreshListAsync()
        {
            if (Session.CurrentUser == null) return;
            try
            {
                _attempts = await Session.Api.GetAttemptsAsync(studentId: Session.CurrentUser.Id);
                RenderList();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderList()
        {
            lv.Items.Clear();
            string search = txtSearch.Text.Trim().ToLower();

            foreach (AttemptDto a in _attempts)
            {
                if (search != "" && !a.QuizTitle.ToLower().Contains(search)) continue;

                var item = new ListViewItem(a.QuizTitle);
                item.SubItems.Add(a.Score + " / " + a.TotalMarks + "  (" + a.Percentage + "%)");
                item.SubItems.Add(a.SubmittedAt.HasValue ? a.SubmittedAt.Value.ToString("dd MMM yyyy HH:mm") : "-");
                item.SubItems.Add(a.Passed ? "Passed" : "Failed");
                item.UseItemStyleForSubItems = false;
                item.SubItems[3].ForeColor = a.Passed ? Theme.Leaf : Theme.Brick;
                lv.Items.Add(item);
            }
        }
    }
}
