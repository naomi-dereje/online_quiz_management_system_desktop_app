namespace QuizMaster.Forms
{
    partial class DepartmentHeadMainForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.statusMain = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlSide = new System.Windows.Forms.Panel();
            this.btnOverview = new System.Windows.Forms.Button();
            this.btnApprovals = new System.Windows.Forms.Button();
            this.btnStudentsResults = new System.Windows.Forms.Button();
            this.btnActivity = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.statusMain.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.pnlSide.SuspendLayout();
            this.SuspendLayout();
            //
            // statusMain
            //
            this.statusMain.BackColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.statusMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblUser});
            this.statusMain.Location = new System.Drawing.Point(0, 758);
            this.statusMain.Name = "statusMain";
            this.statusMain.Size = new System.Drawing.Size(1195, 32);
            this.statusMain.TabIndex = 0;
            //
            // lblStatus
            //
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1000, 25);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Read-only Department Head Overview";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblUser
            //
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(180, 25);
            this.lblUser.Text = "Department Head";
            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1195, 36);
            this.menuStrip1.TabIndex = 1;
            //
            // fileToolStripMenuItem
            //
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logoutToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Text = "File";
            //
            // logoutToolStripMenuItem
            //
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            //
            // exitToolStripMenuItem
            //
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            //
            // helpToolStripMenuItem
            //
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Text = "Help";
            //
            // aboutToolStripMenuItem
            //
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            //
            // pnlSide
            //
            this.pnlSide.BackColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.pnlSide.Controls.Add(this.btnLogout);
            this.pnlSide.Controls.Add(this.btnActivity);
            this.pnlSide.Controls.Add(this.btnStudentsResults);
            this.pnlSide.Controls.Add(this.btnApprovals);
            this.pnlSide.Controls.Add(this.btnOverview);
            this.pnlSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSide.Location = new System.Drawing.Point(0, 36);
            this.pnlSide.Name = "pnlSide";
            this.pnlSide.Padding = new System.Windows.Forms.Padding(12, 20, 12, 20);
            this.pnlSide.Size = new System.Drawing.Size(220, 722);
            this.pnlSide.TabIndex = 2;
            //
            // btnOverview
            //
            this.btnOverview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOverview.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOverview.FlatAppearance.BorderSize = 0;
            this.btnOverview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOverview.Location = new System.Drawing.Point(12, 20);
            this.btnOverview.Name = "btnOverview";
            this.btnOverview.Size = new System.Drawing.Size(196, 46);
            this.btnOverview.TabIndex = 0;
            this.btnOverview.Text = "Overview";
            this.btnOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOverview.UseVisualStyleBackColor = false;
            //
            // btnApprovals
            //
            this.btnApprovals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApprovals.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnApprovals.FlatAppearance.BorderSize = 0;
            this.btnApprovals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprovals.Location = new System.Drawing.Point(12, 66);
            this.btnApprovals.Name = "btnApprovals";
            this.btnApprovals.Size = new System.Drawing.Size(196, 46);
            this.btnApprovals.TabIndex = 1;
            this.btnApprovals.Text = "Student Approvals";
            this.btnApprovals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnApprovals.UseVisualStyleBackColor = false;
            //
            // btnStudentsResults
            //
            this.btnStudentsResults.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStudentsResults.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnStudentsResults.FlatAppearance.BorderSize = 0;
            this.btnStudentsResults.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudentsResults.Location = new System.Drawing.Point(12, 66);
            this.btnStudentsResults.Name = "btnStudentsResults";
            this.btnStudentsResults.Size = new System.Drawing.Size(196, 46);
            this.btnStudentsResults.TabIndex = 1;
            this.btnStudentsResults.Text = "Students & Results";
            this.btnStudentsResults.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStudentsResults.UseVisualStyleBackColor = false;
            //
            // btnActivity
            //
            this.btnActivity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActivity.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnActivity.FlatAppearance.BorderSize = 0;
            this.btnActivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivity.Location = new System.Drawing.Point(12, 112);
            this.btnActivity.Name = "btnActivity";
            this.btnActivity.Size = new System.Drawing.Size(196, 46);
            this.btnActivity.TabIndex = 2;
            this.btnActivity.Text = "Activity History";
            this.btnActivity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnActivity.UseVisualStyleBackColor = false;
            //
            // btnLogout
            //
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(184, 68, 47);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.btnLogout.Location = new System.Drawing.Point(12, 656);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(196, 46);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            //
            // pnlContent
            //
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(220, 36);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(24);
            this.pnlContent.Size = new System.Drawing.Size(975, 722);
            this.pnlContent.TabIndex = 3;
            //
            // DepartmentHeadMainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.ClientSize = new System.Drawing.Size(1195, 790);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSide);
            this.Controls.Add(this.statusMain);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "DepartmentHeadMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QuizMaster – Department Head";
            this.Load += new System.EventHandler(this.DepartmentHeadMainForm_Load);
            this.statusMain.ResumeLayout(false);
            this.statusMain.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlSide.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.StatusStrip statusMain;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.Panel pnlSide;
        private System.Windows.Forms.Button btnOverview;
        private System.Windows.Forms.Button btnApprovals;
        private System.Windows.Forms.Button btnStudentsResults;
        private System.Windows.Forms.Button btnActivity;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
    }
}
