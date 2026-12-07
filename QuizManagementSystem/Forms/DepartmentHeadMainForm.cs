using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuizMaster.Helpers;
using QuizMaster.Models;
using QuizMaster.Services;

namespace QuizMaster.Forms
{
    public partial class DepartmentHeadMainForm : Form
    {
        private Button[] navButtons;

        public DepartmentHeadMainForm()
        {
            InitializeComponent();
            navButtons = new[] { btnOverview, btnApprovals, btnStudentsResults, btnActivity };
            btnOverview.Click += (s, e) => OpenTab(0);
            btnApprovals.Click += (s, e) => OpenTab(1);
            btnStudentsResults.Click += (s, e) => OpenTab(2);
            btnActivity.Click += (s, e) => OpenTab(3);
            btnLogout.Click += (s, e) => Close();
        }

        private void DepartmentHeadMainForm_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser != null)
            {
                lblUser.Text = Session.CurrentUser.FullName + " (Department Head)";
            }
            OpenTab(0);
        }

        private void OpenTab(int index)
        {
            for (int i = 0; i < navButtons.Length; i++)
            {
                bool on = (i == index);
                navButtons[i].BackColor = on ? Theme.Mustard : Theme.Slate;
                navButtons[i].ForeColor = on ? Theme.Slate : Theme.Chalk;
                navButtons[i].Font = new Font("Segoe UI", 10, on ? FontStyle.Bold : FontStyle.Regular);
            }

            pnlContent.Controls.Clear();
            Control view;
            if (index == 0) view = BuildOverview();
            else if (index == 1) view = BuildStudentApprovals();
            else if (index == 2) view = BuildStudentsAndResults();
            else view = BuildActivityHistory();

            view.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(view);
        }

        private Control BuildOverview()
        {
            var panel = new Panel { BackColor = Theme.Chalk };

            var heading = new Label
            {
                Text = "Department Overview",
                Font = new Font("Georgia", 18F),
                ForeColor = Theme.Slate,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            int lecturers = DataStore.Users.Count(u => u.Role == Role.Lecturer);
            int students = DataStore.Users.Count(u => u.Role == Role.Student);
            int totalQuizzes = DataStore.Quizzes.Count;
            int published = DataStore.Quizzes.Count(q => q.Status == QuizStatus.Published && q.AvailableUntil.Date >= DateTime.Today);
            int draft = DataStore.Quizzes.Count(q => q.Status == QuizStatus.Draft);
            int closed = DataStore.Quizzes.Count(q => q.Status == QuizStatus.Published && q.AvailableUntil.Date < DateTime.Today);

            var submitted = DataStore.Attempts.Where(a => a.SubmittedAt != null).ToList();
            string passText = submitted.Count == 0
                ? "-"
                : Math.Round(submitted.Count(a => QuizRules.Passed(a.Percentage)) * 100.0 / submitted.Count, 1) + "%";
            string avgText = submitted.Count == 0
                ? "-"
                : Math.Round(submitted.Average(a => a.Percentage), 1) + "%";

            var card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(0, 50),
                Size = new Size(880, 90)
            };
            card.Controls.Add(new Label
            {
                AutoSize = true,
                Location = new Point(14, 14),
                ForeColor = Theme.Slate,
                Text = "Lecturers: " + lecturers
                    + "   |   Students: " + students
                    + "   |   Quizzes: " + totalQuizzes
                    + " (Published: " + published + ", Draft: " + draft + ", Closed: " + closed + ")"
                    + "\nSubmitted Attempts: " + submitted.Count
                    + "   |   Overall Pass Rate: " + passText
                    + "   |   Overall Average: " + avgText
            });

            var subTitle = new Label
            {
                Text = "Quiz Activity by Lecturer",
                Font = new Font("Georgia", 13F),
                ForeColor = Theme.Slate,
                AutoSize = true,
                Location = new Point(0, 158)
            };

            var lv = CreateListView(new Point(0, 194), new Size(880, 360));
            lv.Columns.Add("Lecturer", 190);
            lv.Columns.Add("ID", 90);
            lv.Columns.Add("Quizzes", 85);
            lv.Columns.Add("Published", 95);
            lv.Columns.Add("Draft", 75);
            lv.Columns.Add("Closed", 80);
            lv.Columns.Add("Attempts", 105);
            lv.Columns.Add("Avg Score", 110);

            foreach (User l in DataStore.Users.Where(u => u.Role == Role.Lecturer).OrderBy(u => u.FullName))
            {
                var lQuizzes = DataStore.Quizzes.Where(q => q.CreatedByLecturerId == l.Id).ToList();
                var lQuizIds = lQuizzes.Select(q => q.Id).ToList();
                var lAttempts = submitted.Where(a => lQuizIds.Contains(a.QuizId)).ToList();

                int lPub = lQuizzes.Count(q => q.Status == QuizStatus.Published && q.AvailableUntil.Date >= DateTime.Today);
                int lDraft = lQuizzes.Count(q => q.Status == QuizStatus.Draft);
                int lClosed = lQuizzes.Count(q => q.Status == QuizStatus.Published && q.AvailableUntil.Date < DateTime.Today);
                string lAvg = lAttempts.Count == 0 ? "-" : Math.Round(lAttempts.Average(a => a.Percentage), 1) + "%";

                var item = new ListViewItem(l.FullName);
                item.SubItems.Add(l.SchoolId);
                item.SubItems.Add(lQuizzes.Count.ToString());
                item.SubItems.Add(lPub.ToString());
                item.SubItems.Add(lDraft.ToString());
                item.SubItems.Add(lClosed.ToString());
                item.SubItems.Add(lAttempts.Count.ToString());
                item.SubItems.Add(lAvg);
                lv.Items.Add(item);
            }

            panel.Controls.Add(lv);
            panel.Controls.Add(subTitle);
            panel.Controls.Add(card);
            panel.Controls.Add(heading);
            return panel;
        }

        private Control BuildStudentApprovals()
        {
            var panel = new Panel { BackColor = Theme.Chalk };
            User selected = null;
            bool refreshing = false;

            var heading = new Label
            {
                Text = "Student Approvals & Group Assignment",
                Font = new Font("Georgia", 18F),
                ForeColor = Theme.Slate,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            var cmbFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(495, 8),
                Size = new Size(135, 34)
            };
            cmbFilter.Items.AddRange(new object[] { "All", "Pending", "Approved", "Rejected" });
            cmbFilter.SelectedIndex = 0;

            var txtSearch = new TextBox
            {
                Location = new Point(645, 8),
                Size = new Size(235, 34)
            };

            var lv = CreateListView(new Point(0, 52), new Size(880, 240));
            lv.Columns.Add("Student ID", 105);
            lv.Columns.Add("Full Name", 175);
            lv.Columns.Add("Email", 185);
            lv.Columns.Add("Status", 95);
            lv.Columns.Add("Department", 175);
            lv.Columns.Add("Year", 65);
            lv.Columns.Add("Sem", 65);

            var formPanel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(0, 306),
                Size = new Size(880, 175)
            };

            var lblSelected = new Label
            {
                Text = "Select a student above to approve/reject and assign their group.",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Theme.Slate,
                AutoSize = true,
                Location = new Point(14, 12)
            };

            var lblDept = new Label { Text = "Department", AutoSize = true, ForeColor = Theme.Slate, Location = new Point(14, 48) };
            var cmbDept = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(14, 76),
                Size = new Size(260, 34)
            };
            cmbDept.Items.AddRange(DataStore.Departments);
            if (cmbDept.Items.Count > 0) cmbDept.SelectedIndex = 0;

            var lblYear = new Label { Text = "Academic Year", AutoSize = true, ForeColor = Theme.Slate, Location = new Point(296, 48) };
            var numYear = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 6,
                Value = 1,
                Location = new Point(296, 76),
                Size = new Size(110, 34)
            };

            var lblSem = new Label { Text = "Semester", AutoSize = true, ForeColor = Theme.Slate, Location = new Point(428, 48) };
            var numSem = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 3,
                Value = 1,
                Location = new Point(428, 76),
                Size = new Size(110, 34)
            };

            var btnApprove = new Button
            {
                Text = "Approve & Assign",
                BackColor = Theme.Leaf,
                ForeColor = Theme.Chalk,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(14, 124),
                Size = new Size(170, 36)
            };
            btnApprove.FlatAppearance.BorderSize = 0;

            var btnReject = new Button
            {
                Text = "Reject",
                BackColor = Theme.Brick,
                ForeColor = Theme.Chalk,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(198, 124),
                Size = new Size(110, 36)
            };
            btnReject.FlatAppearance.BorderSize = 0;

            var lblMsg = new Label
            {
                AutoSize = true,
                Location = new Point(326, 130)
            };

            formPanel.Controls.AddRange(new Control[]
            {
                lblSelected, lblDept, cmbDept, lblYear, numYear, lblSem, numSem, btnApprove, btnReject, lblMsg
            });

            void Populate()
            {
                refreshing = true;
                lv.Items.Clear();
                string filter = cmbFilter.Text;
                string q = txtSearch.Text.Trim().ToLower();

                foreach (User s in DataStore.Users.Where(u => u.Role == Role.Student).OrderBy(u => u.ApprovalStatus).ThenBy(u => u.FullName))
                {
                    string st = s.ApprovalStatus.ToString();
                    if (filter != "All" && st != filter) continue;
                    if (q != "" && !s.FullName.ToLower().Contains(q) && !s.SchoolId.ToLower().Contains(q)) continue;

                    var item = new ListViewItem(s.SchoolId);
                    item.SubItems.Add(s.FullName);
                    item.SubItems.Add(s.Email);
                    item.SubItems.Add(st);
                    item.SubItems.Add(string.IsNullOrEmpty(s.Department) ? "-" : s.Department);
                    item.SubItems.Add(s.AcademicYear > 0 ? s.AcademicYear.ToString() : "-");
                    item.SubItems.Add(s.Semester > 0 ? s.Semester.ToString() : "-");
                    item.UseItemStyleForSubItems = false;
                    item.SubItems[3].ForeColor = s.ApprovalStatus == ApprovalStatus.Approved
                        ? Theme.Leaf
                        : (s.ApprovalStatus == ApprovalStatus.Rejected ? Theme.Brick : Color.FromArgb(122, 79, 0));
                    item.Tag = s;
                    lv.Items.Add(item);
                    if (s == selected) item.Selected = true;
                }
                refreshing = false;
            }

            lv.SelectedIndexChanged += (s, e) =>
            {
                if (refreshing || lv.SelectedItems.Count == 0) return;
                selected = (User)lv.SelectedItems[0].Tag;
                lblSelected.Text = selected.FullName + " (" + selected.SchoolId + ") — " + selected.ApprovalStatus;
                if (!string.IsNullOrEmpty(selected.Department)) cmbDept.SelectedItem = selected.Department;
                else if (cmbDept.Items.Count > 0) cmbDept.SelectedIndex = 0;
                numYear.Value = selected.AcademicYear >= 1 ? selected.AcademicYear : 1;
                numSem.Value = selected.Semester >= 1 ? selected.Semester : 1;
                lblMsg.Text = "";
            };

            btnApprove.Click += (s, e) =>
            {
                if (selected == null)
                {
                    lblMsg.ForeColor = Theme.Brick;
                    lblMsg.Text = "Select a student first.";
                    return;
                }
                if (cmbDept.SelectedItem == null)
                {
                    lblMsg.ForeColor = Theme.Brick;
                    lblMsg.Text = "Select a department.";
                    return;
                }
                selected.Department = cmbDept.SelectedItem.ToString();
                selected.AcademicYear = (int)numYear.Value;
                selected.Semester = (int)numSem.Value;
                selected.ApprovalStatus = ApprovalStatus.Approved;

                DataStore.LogActivity(Session.CurrentUser, "Approved Student",
                    selected.FullName + " -> " + selected.Department + " (Y" + selected.AcademicYear + " S" + selected.Semester + ")");
                lblSelected.Text = selected.FullName + " (" + selected.SchoolId + ") — Approved";
                lblMsg.ForeColor = Theme.Leaf;
                lblMsg.Text = "Student approved and group assigned.";
                Populate();
            };

            btnReject.Click += (s, e) =>
            {
                if (selected == null)
                {
                    lblMsg.ForeColor = Theme.Brick;
                    lblMsg.Text = "Select a student first.";
                    return;
                }
                selected.ApprovalStatus = ApprovalStatus.Rejected;
                DataStore.LogActivity(Session.CurrentUser, "Rejected Student", selected.FullName + " (" + selected.SchoolId + ")");
                lblSelected.Text = selected.FullName + " (" + selected.SchoolId + ") — Rejected";
                lblMsg.ForeColor = Theme.Brick;
                lblMsg.Text = "Student rejected.";
                Populate();
            };

            cmbFilter.SelectedIndexChanged += (s, e) => Populate();
            txtSearch.TextChanged += (s, e) => Populate();
            Populate();

            panel.Controls.Add(formPanel);
            panel.Controls.Add(lv);
            panel.Controls.Add(txtSearch);
            panel.Controls.Add(cmbFilter);
            panel.Controls.Add(heading);
            return panel;
        }

        private Control BuildStudentsAndResults()
        {
            var panel = new Panel { BackColor = Theme.Chalk };

            var heading = new Label
            {
                Text = "Student Participation & Results (Read-Only)",
                Font = new Font("Georgia", 18F),
                ForeColor = Theme.Slate,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            var txtSearch = new TextBox
            {
                Location = new Point(620, 8),
                Size = new Size(260, 34)
            };
            var lblSearch = new Label
            {
                Text = "Search:",
                AutoSize = true,
                ForeColor = Theme.Slate,
                Location = new Point(548, 12)
            };

            var lvStudents = CreateListView(new Point(0, 52), new Size(880, 210));
            lvStudents.Columns.Add("Student ID", 110);
            lvStudents.Columns.Add("Full Name", 210);
            lvStudents.Columns.Add("Attempts", 95);
            lvStudents.Columns.Add("Passed", 95);
            lvStudents.Columns.Add("Failed", 95);
            lvStudents.Columns.Add("Avg Score", 120);

            var lblAttempts = new Label
            {
                Text = "Submitted Attempts",
                Font = new Font("Georgia", 13F),
                ForeColor = Theme.Slate,
                AutoSize = true,
                Location = new Point(0, 276)
            };

            var lvAttempts = CreateListView(new Point(0, 310), new Size(880, 240));
            lvAttempts.Columns.Add("Student", 200);
            lvAttempts.Columns.Add("Quiz", 220);
            lvAttempts.Columns.Add("Score", 105);
            lvAttempts.Columns.Add("Percentage", 105);
            lvAttempts.Columns.Add("Status", 95);
            lvAttempts.Columns.Add("Submitted", 145);

            void Populate()
            {
                string q = txtSearch.Text.Trim().ToLower();
                lvStudents.Items.Clear();
                foreach (User s in DataStore.Users.Where(u => u.Role == Role.Student).OrderBy(u => u.FullName))
                {
                    if (q != "" && !s.FullName.ToLower().Contains(q) && !s.SchoolId.ToLower().Contains(q)) continue;
                    var mine = DataStore.Attempts.Where(a => a.StudentId == s.Id && a.SubmittedAt != null).ToList();
                    int passed = mine.Count(a => QuizRules.Passed(a.Percentage));
                    int failed = mine.Count - passed;
                    string avg = mine.Count == 0 ? "-" : Math.Round(mine.Average(a => a.Percentage), 1) + "%";

                    var item = new ListViewItem(s.SchoolId);
                    item.SubItems.Add(s.FullName);
                    item.SubItems.Add(mine.Count.ToString());
                    item.SubItems.Add(passed.ToString());
                    item.SubItems.Add(failed.ToString());
                    item.SubItems.Add(avg);
                    lvStudents.Items.Add(item);
                }

                lvAttempts.Items.Clear();
                foreach (Attempt a in DataStore.Attempts.Where(x => x.SubmittedAt != null).OrderByDescending(x => x.SubmittedAt))
                {
                    User student = DataStore.Users.FirstOrDefault(u => u.Id == a.StudentId);
                    Quiz quiz = DataStore.Quizzes.FirstOrDefault(z => z.Id == a.QuizId);
                    string sText = student == null ? "Student #" + a.StudentId : student.FullName + " (" + student.SchoolId + ")";
                    string qText = quiz == null ? "(deleted quiz)" : quiz.Title;

                    if (q != "" && !sText.ToLower().Contains(q) && !qText.ToLower().Contains(q)) continue;

                    int total = quiz == null ? 0 : QuizRules.TotalMarks(quiz);
                    bool ok = QuizRules.Passed(a.Percentage);
                    var item = new ListViewItem(sText);
                    item.SubItems.Add(qText);
                    item.SubItems.Add(a.Score + " / " + total);
                    item.SubItems.Add(a.Percentage + "%");
                    item.SubItems.Add(ok ? "Passed" : "Failed");
                    item.SubItems.Add(a.SubmittedAt.Value.ToString("dd MMM yyyy HH:mm"));
                    item.UseItemStyleForSubItems = false;
                    item.SubItems[4].ForeColor = ok ? Theme.Leaf : Theme.Brick;
                    lvAttempts.Items.Add(item);
                }
            }

            txtSearch.TextChanged += (s, e) => Populate();
            Populate();

            panel.Controls.Add(lvAttempts);
            panel.Controls.Add(lblAttempts);
            panel.Controls.Add(lvStudents);
            panel.Controls.Add(txtSearch);
            panel.Controls.Add(lblSearch);
            panel.Controls.Add(heading);
            return panel;
        }

        private Control BuildActivityHistory()
        {
            var panel = new Panel { BackColor = Theme.Chalk };

            var heading = new Label
            {
                Text = "Activity History",
                Font = new Font("Georgia", 18F),
                ForeColor = Theme.Slate,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            var txtSearch = new TextBox
            {
                Location = new Point(620, 8),
                Size = new Size(260, 34)
            };
            var lblSearch = new Label
            {
                Text = "Search:",
                AutoSize = true,
                ForeColor = Theme.Slate,
                Location = new Point(548, 12)
            };

            var lv = CreateListView(new Point(0, 56), new Size(880, 495));
            lv.Columns.Add("Time", 155);
            lv.Columns.Add("User", 160);
            lv.Columns.Add("Role", 95);
            lv.Columns.Add("Action", 155);
            lv.Columns.Add("Details", 300);

            void Populate()
            {
                string q = txtSearch.Text.Trim().ToLower();
                lv.Items.Clear();
                foreach (ActivityLog log in DataStore.Activities.OrderByDescending(x => x.Timestamp).ThenByDescending(x => x.Id))
                {
                    if (q != "" &&
                        !log.ActorName.ToLower().Contains(q) &&
                        !log.Action.ToLower().Contains(q) &&
                        !log.Details.ToLower().Contains(q))
                    {
                        continue;
                    }
                    var item = new ListViewItem(log.Timestamp.ToString("dd MMM yyyy HH:mm"));
                    item.SubItems.Add(log.ActorName);
                    item.SubItems.Add(log.ActorRole);
                    item.SubItems.Add(log.Action);
                    item.SubItems.Add(log.Details);
                    lv.Items.Add(item);
                }
            }

            txtSearch.TextChanged += (s, e) => Populate();
            Populate();

            panel.Controls.Add(lv);
            panel.Controls.Add(txtSearch);
            panel.Controls.Add(lblSearch);
            panel.Controls.Add(heading);
            return panel;
        }

        private static ListView CreateListView(Point location, Size size)
        {
            return new ListView
            {
                BackColor = Color.White,
                FullRowSelect = true,
                GridLines = true,
                HideSelection = false,
                Location = location,
                MultiSelect = false,
                Size = size,
                View = View.Details
            };
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e) { Close(); }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) { Application.Exit(); }
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("QuizMaster – Department Head Overview", "About");
        }
    }
}
