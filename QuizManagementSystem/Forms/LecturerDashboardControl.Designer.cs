namespace QuizMaster.Forms
{
    partial class LecturerDashboardControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblHello = new System.Windows.Forms.Label();
            this.pnlQuizCard = new System.Windows.Forms.Panel();
            this.lblQuizCardTitle = new System.Windows.Forms.Label();
            this.lblQuizCounts = new System.Windows.Forms.Label();
            this.pnlAttemptCard = new System.Windows.Forms.Panel();
            this.lblAttemptCardTitle = new System.Windows.Forms.Label();
            this.lblAttemptStats = new System.Windows.Forms.Label();
            this.lblBreakdown = new System.Windows.Forms.Label();
            this.lvQuizzes = new System.Windows.Forms.ListView();
            this.colQuiz = new System.Windows.Forms.ColumnHeader();
            this.colStatus = new System.Windows.Forms.ColumnHeader();
            this.colQuestions = new System.Windows.Forms.ColumnHeader();
            this.colAttempts = new System.Windows.Forms.ColumnHeader();
            this.colPassRate = new System.Windows.Forms.ColumnHeader();
            this.colAvg = new System.Windows.Forms.ColumnHeader();
            this.pnlQuizCard.SuspendLayout();
            this.pnlAttemptCard.SuspendLayout();
            this.SuspendLayout();
            //
            // lblHello
            //
            this.lblHello.AutoSize = true;
            this.lblHello.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHello.ForeColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.lblHello.Location = new System.Drawing.Point(0, 0);
            this.lblHello.Name = "lblHello";
            this.lblHello.TabIndex = 0;
            this.lblHello.Text = "Lecturer Dashboard";
            //
            // pnlQuizCard
            //
            this.pnlQuizCard.BackColor = System.Drawing.Color.White;
            this.pnlQuizCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuizCard.Controls.Add(this.lblQuizCounts);
            this.pnlQuizCard.Controls.Add(this.lblQuizCardTitle);
            this.pnlQuizCard.Location = new System.Drawing.Point(0, 56);
            this.pnlQuizCard.Name = "pnlQuizCard";
            this.pnlQuizCard.Size = new System.Drawing.Size(420, 125);
            this.pnlQuizCard.TabIndex = 1;
            //
            // lblQuizCardTitle
            //
            this.lblQuizCardTitle.AutoSize = true;
            this.lblQuizCardTitle.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuizCardTitle.ForeColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.lblQuizCardTitle.Location = new System.Drawing.Point(14, 12);
            this.lblQuizCardTitle.Name = "lblQuizCardTitle";
            this.lblQuizCardTitle.TabIndex = 0;
            this.lblQuizCardTitle.Text = "My Quizzes by Status";
            //
            // lblQuizCounts
            //
            this.lblQuizCounts.AutoSize = true;
            this.lblQuizCounts.ForeColor = System.Drawing.Color.FromArgb(74, 90, 92);
            this.lblQuizCounts.Location = new System.Drawing.Point(14, 52);
            this.lblQuizCounts.Name = "lblQuizCounts";
            this.lblQuizCounts.TabIndex = 1;
            this.lblQuizCounts.Text = "Total: 0";
            //
            // pnlAttemptCard
            //
            this.pnlAttemptCard.BackColor = System.Drawing.Color.White;
            this.pnlAttemptCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAttemptCard.Controls.Add(this.lblAttemptStats);
            this.pnlAttemptCard.Controls.Add(this.lblAttemptCardTitle);
            this.pnlAttemptCard.Location = new System.Drawing.Point(442, 56);
            this.pnlAttemptCard.Name = "pnlAttemptCard";
            this.pnlAttemptCard.Size = new System.Drawing.Size(424, 125);
            this.pnlAttemptCard.TabIndex = 2;
            //
            // lblAttemptCardTitle
            //
            this.lblAttemptCardTitle.AutoSize = true;
            this.lblAttemptCardTitle.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttemptCardTitle.ForeColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.lblAttemptCardTitle.Location = new System.Drawing.Point(14, 12);
            this.lblAttemptCardTitle.Name = "lblAttemptCardTitle";
            this.lblAttemptCardTitle.TabIndex = 0;
            this.lblAttemptCardTitle.Text = "Student Attempts & Results";
            //
            // lblAttemptStats
            //
            this.lblAttemptStats.AutoSize = true;
            this.lblAttemptStats.ForeColor = System.Drawing.Color.FromArgb(74, 90, 92);
            this.lblAttemptStats.Location = new System.Drawing.Point(14, 52);
            this.lblAttemptStats.Name = "lblAttemptStats";
            this.lblAttemptStats.TabIndex = 1;
            this.lblAttemptStats.Text = "Attempts: 0";
            //
            // lblBreakdown
            //
            this.lblBreakdown.AutoSize = true;
            this.lblBreakdown.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreakdown.ForeColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.lblBreakdown.Location = new System.Drawing.Point(0, 202);
            this.lblBreakdown.Name = "lblBreakdown";
            this.lblBreakdown.TabIndex = 3;
            this.lblBreakdown.Text = "Quiz Summary";
            //
            // lvQuizzes
            //
            this.lvQuizzes.BackColor = System.Drawing.Color.White;
            this.lvQuizzes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colQuiz,
            this.colStatus,
            this.colQuestions,
            this.colAttempts,
            this.colPassRate,
            this.colAvg});
            this.lvQuizzes.FullRowSelect = true;
            this.lvQuizzes.GridLines = true;
            this.lvQuizzes.HideSelection = false;
            this.lvQuizzes.Location = new System.Drawing.Point(0, 240);
            this.lvQuizzes.MultiSelect = false;
            this.lvQuizzes.Name = "lvQuizzes";
            this.lvQuizzes.Size = new System.Drawing.Size(866, 260);
            this.lvQuizzes.TabIndex = 4;
            this.lvQuizzes.UseCompatibleStateImageBehavior = false;
            this.lvQuizzes.View = System.Windows.Forms.View.Details;
            //
            // colQuiz
            //
            this.colQuiz.Text = "Quiz";
            this.colQuiz.Width = 260;
            //
            // colStatus
            //
            this.colStatus.Text = "Status";
            this.colStatus.Width = 110;
            //
            // colQuestions
            //
            this.colQuestions.Text = "Questions";
            this.colQuestions.Width = 110;
            //
            // colAttempts
            //
            this.colAttempts.Text = "Attempts";
            this.colAttempts.Width = 110;
            //
            // colPassRate
            //
            this.colPassRate.Text = "Pass Rate";
            this.colPassRate.Width = 130;
            //
            // colAvg
            //
            this.colAvg.Text = "Avg Score";
            this.colAvg.Width = 130;
            //
            // LecturerDashboardControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.Controls.Add(this.lvQuizzes);
            this.Controls.Add(this.lblBreakdown);
            this.Controls.Add(this.pnlAttemptCard);
            this.Controls.Add(this.pnlQuizCard);
            this.Controls.Add(this.lblHello);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "LecturerDashboardControl";
            this.Size = new System.Drawing.Size(931, 657);
            this.Load += new System.EventHandler(this.LecturerDashboardControl_Load);
            this.pnlQuizCard.ResumeLayout(false);
            this.pnlQuizCard.PerformLayout();
            this.pnlAttemptCard.ResumeLayout(false);
            this.pnlAttemptCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHello;
        private System.Windows.Forms.Panel pnlQuizCard;
        private System.Windows.Forms.Label lblQuizCardTitle;
        private System.Windows.Forms.Label lblQuizCounts;
        private System.Windows.Forms.Panel pnlAttemptCard;
        private System.Windows.Forms.Label lblAttemptCardTitle;
        private System.Windows.Forms.Label lblAttemptStats;
        private System.Windows.Forms.Label lblBreakdown;
        private System.Windows.Forms.ListView lvQuizzes;
        private System.Windows.Forms.ColumnHeader colQuiz;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colQuestions;
        private System.Windows.Forms.ColumnHeader colAttempts;
        private System.Windows.Forms.ColumnHeader colPassRate;
        private System.Windows.Forms.ColumnHeader colAvg;
    }
}
