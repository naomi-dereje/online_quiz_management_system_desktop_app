namespace QuizMaster.Forms
{
    partial class LecturerStudentsControl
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
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lvStudents = new System.Windows.Forms.ListView();
            this.colSchoolId = new System.Windows.Forms.ColumnHeader();
            this.colName = new System.Windows.Forms.ColumnHeader();
            this.colEmail = new System.Windows.Forms.ColumnHeader();
            this.colAttempts = new System.Windows.Forms.ColumnHeader();
            this.colPassed = new System.Windows.Forms.ColumnHeader();
            this.colAvg = new System.Windows.Forms.ColumnHeader();
            this.colLast = new System.Windows.Forms.ColumnHeader();
            this.SuspendLayout();
            //
            // lblHeading
            //
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.lblHeading.Location = new System.Drawing.Point(0, 0);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Students";
            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(74, 90, 92);
            this.lblSearch.Location = new System.Drawing.Point(530, 12);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search:";
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(602, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(264, 34);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // lblSummary
            //
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.lblSummary.Location = new System.Drawing.Point(0, 52);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.TabIndex = 3;
            this.lblSummary.Text = "Students: 0";
            //
            // lvStudents
            //
            this.lvStudents.BackColor = System.Drawing.Color.White;
            this.lvStudents.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSchoolId,
            this.colName,
            this.colEmail,
            this.colAttempts,
            this.colPassed,
            this.colAvg,
            this.colLast});
            this.lvStudents.FullRowSelect = true;
            this.lvStudents.GridLines = true;
            this.lvStudents.HideSelection = false;
            this.lvStudents.Location = new System.Drawing.Point(0, 88);
            this.lvStudents.MultiSelect = false;
            this.lvStudents.Name = "lvStudents";
            this.lvStudents.Size = new System.Drawing.Size(866, 410);
            this.lvStudents.TabIndex = 4;
            this.lvStudents.UseCompatibleStateImageBehavior = false;
            this.lvStudents.View = System.Windows.Forms.View.Details;
            //
            // colSchoolId
            //
            this.colSchoolId.Text = "Student ID";
            this.colSchoolId.Width = 110;
            //
            // colName
            //
            this.colName.Text = "Full Name";
            this.colName.Width = 175;
            //
            // colEmail
            //
            this.colEmail.Text = "Email";
            this.colEmail.Width = 190;
            //
            // colAttempts
            //
            this.colAttempts.Text = "Attempts";
            this.colAttempts.Width = 85;
            //
            // colPassed
            //
            this.colPassed.Text = "Passed";
            this.colPassed.Width = 75;
            //
            // colAvg
            //
            this.colAvg.Text = "Avg Score";
            this.colAvg.Width = 95;
            //
            // colLast
            //
            this.colLast.Text = "Last Activity";
            this.colLast.Width = 125;
            //
            // LecturerStudentsControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.Controls.Add(this.lvStudents);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "LecturerStudentsControl";
            this.Size = new System.Drawing.Size(931, 657);
            this.Load += new System.EventHandler(this.LecturerStudentsControl_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.ListView lvStudents;
        private System.Windows.Forms.ColumnHeader colSchoolId;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colEmail;
        private System.Windows.Forms.ColumnHeader colAttempts;
        private System.Windows.Forms.ColumnHeader colPassed;
        private System.Windows.Forms.ColumnHeader colAvg;
        private System.Windows.Forms.ColumnHeader colLast;
    }
}
