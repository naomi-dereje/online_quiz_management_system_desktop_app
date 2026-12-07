namespace QuizMaster.Forms
{
    partial class LecturerResultsControl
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
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblQuiz = new System.Windows.Forms.Label();
            this.cmbQuiz = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lvResults = new System.Windows.Forms.ListView();
            this.colStudent = new System.Windows.Forms.ColumnHeader();
            this.colQuiz = new System.Windows.Forms.ColumnHeader();
            this.colScore = new System.Windows.Forms.ColumnHeader();
            this.colPercent = new System.Windows.Forms.ColumnHeader();
            this.colStatus = new System.Windows.Forms.ColumnHeader();
            this.colSubmitted = new System.Windows.Forms.ColumnHeader();
            this.btnView = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblHeading
            //
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.lblHeading.Location = new System.Drawing.Point(0, 0);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(185, 41);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Quiz Results";
            //
            // lblQuiz
            //
            this.lblQuiz.AutoSize = true;
            this.lblQuiz.ForeColor = System.Drawing.Color.FromArgb(74, 90, 92);
            this.lblQuiz.Location = new System.Drawing.Point(210, 12);
            this.lblQuiz.Name = "lblQuiz";
            this.lblQuiz.TabIndex = 1;
            this.lblQuiz.Text = "Quiz:";
            //
            // cmbQuiz
            //
            this.cmbQuiz.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuiz.FormattingEnabled = true;
            this.cmbQuiz.Location = new System.Drawing.Point(262, 8);
            this.cmbQuiz.Name = "cmbQuiz";
            this.cmbQuiz.Size = new System.Drawing.Size(230, 36);
            this.cmbQuiz.TabIndex = 2;
            this.cmbQuiz.SelectedIndexChanged += new System.EventHandler(this.cmbQuiz_SelectedIndexChanged);
            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(74, 90, 92);
            this.lblSearch.Location = new System.Drawing.Point(510, 12);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 3;
            this.lblSearch.Text = "Search:";
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(582, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(220, 34);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // lblSummary
            //
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.lblSummary.Location = new System.Drawing.Point(0, 52);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.TabIndex = 5;
            this.lblSummary.Text = "Attempts: 0";
            //
            // lvResults
            //
            this.lvResults.BackColor = System.Drawing.Color.White;
            this.lvResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colStudent,
            this.colQuiz,
            this.colScore,
            this.colPercent,
            this.colStatus,
            this.colSubmitted});
            this.lvResults.FullRowSelect = true;
            this.lvResults.GridLines = true;
            this.lvResults.HideSelection = false;
            this.lvResults.Location = new System.Drawing.Point(0, 88);
            this.lvResults.MultiSelect = false;
            this.lvResults.Name = "lvResults";
            this.lvResults.Size = new System.Drawing.Size(866, 360);
            this.lvResults.TabIndex = 6;
            this.lvResults.UseCompatibleStateImageBehavior = false;
            this.lvResults.View = System.Windows.Forms.View.Details;
            this.lvResults.DoubleClick += new System.EventHandler(this.btnView_Click);
            //
            // colStudent
            //
            this.colStudent.Text = "Student";
            this.colStudent.Width = 200;
            //
            // colQuiz
            //
            this.colQuiz.Text = "Quiz";
            this.colQuiz.Width = 210;
            //
            // colScore
            //
            this.colScore.Text = "Score";
            this.colScore.Width = 100;
            //
            // colPercent
            //
            this.colPercent.Text = "Percentage";
            this.colPercent.Width = 100;
            //
            // colStatus
            //
            this.colStatus.Text = "Status";
            this.colStatus.Width = 90;
            //
            // colSubmitted
            //
            this.colSubmitted.Text = "Submitted";
            this.colSubmitted.Width = 155;
            //
            // btnView
            //
            this.btnView.BackColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.btnView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnView.FlatAppearance.BorderSize = 0;
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.ForeColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.btnView.Location = new System.Drawing.Point(0, 462);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(170, 38);
            this.btnView.TabIndex = 7;
            this.btnView.Text = "View Details";
            this.btnView.UseVisualStyleBackColor = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            //
            // LecturerResultsControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.lvResults);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.cmbQuiz);
            this.Controls.Add(this.lblQuiz);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "LecturerResultsControl";
            this.Size = new System.Drawing.Size(931, 657);
            this.Load += new System.EventHandler(this.LecturerResultsControl_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblQuiz;
        private System.Windows.Forms.ComboBox cmbQuiz;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.ListView lvResults;
        private System.Windows.Forms.ColumnHeader colStudent;
        private System.Windows.Forms.ColumnHeader colQuiz;
        private System.Windows.Forms.ColumnHeader colScore;
        private System.Windows.Forms.ColumnHeader colPercent;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colSubmitted;
        private System.Windows.Forms.Button btnView;
    }
}
