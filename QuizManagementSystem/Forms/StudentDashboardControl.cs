using System;
using System.Linq;
using System.Windows.Forms;
using QuizMaster.Models;
using QuizMaster.Services;

namespace QuizMaster.Forms
{
    public partial class StudentDashboardControl : UserControl
    {
        public StudentDashboardControl()
        {
            InitializeComponent();
            Load += async (s, e) =>
            {
                if (DesignMode || Session.CurrentUser == null) return;
                var me = Session.CurrentUser;
                string groupInfo = me.ApprovalStatus == ApprovalStatus.Approved
                    ? me.Department + " - Year " + me.AcademicYear + ", Sem " + me.Semester
                    : "Status: " + me.ApprovalStatus;
                lblHello.Text = "Hello, " + me.FullName + "!  (" + groupInfo + ")";

                try
                {
                    var available = await Session.Api.GetAvailableQuizzesAsync(me.Id);
                    var mine = await Session.Api.GetAttemptsAsync(studentId: me.Id);

                    lblAvailable.Text = available.Count(q => !q.AlreadyCompleted).ToString();
                    lblCompleted.Text = mine.Count.ToString();
                    lblAverage.Text = mine.Count == 0 ? "-" : Math.Round(mine.Average(a => a.Percentage), 1) + "%";
                }
                catch (ApiException ex)
                {
                    lblAvailable.Text = "-";
                    lblCompleted.Text = "-";
                    lblAverage.Text = "-";
                    MessageBox.Show(ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }
    }
}