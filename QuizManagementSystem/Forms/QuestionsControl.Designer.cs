namespace QuizMaster.Forms
{
    partial class QuestionsControl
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
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lvQuestions = new System.Windows.Forms.ListView();
            this.colNo = new System.Windows.Forms.ColumnHeader();
            this.colQuestion = new System.Windows.Forms.ColumnHeader();
            this.colMarks = new System.Windows.Forms.ColumnHeader();
            this.colOptions = new System.Windows.Forms.ColumnHeader();
            this.colCorrect = new System.Windows.Forms.ColumnHeader();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblQText = new System.Windows.Forms.Label();
            this.txtQuestion = new System.Windows.Forms.TextBox();
            this.lblMarks = new System.Windows.Forms.Label();
            this.numMarks = new System.Windows.Forms.NumericUpDown();
            this.lblOpts = new System.Windows.Forms.Label();
            this.rbOpt1 = new System.Windows.Forms.RadioButton();
            this.txtOpt1 = new System.Windows.Forms.TextBox();
            this.rbOpt2 = new System.Windows.Forms.RadioButton();
            this.txtOpt2 = new System.Windows.Forms.TextBox();
            this.rbOpt3 = new System.Windows.Forms.RadioButton();
            this.txtOpt3 = new System.Windows.Forms.TextBox();
            this.rbOpt4 = new System.Windows.Forms.RadioButton();
            this.txtOpt4 = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMarks)).BeginInit();
            this.SuspendLayout();
            //
            // lblHeading
            //
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.lblHeading.Location = new System.Drawing.Point(0, 0);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(160, 41);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Questions";
            //
            // lblQuiz
            //
            this.lblQuiz.AutoSize = true;
            this.lblQuiz.ForeColor = System.Drawing.Color.FromArgb(74, 90, 92);
            this.lblQuiz.Location = new System.Drawing.Point(180, 12);
            this.lblQuiz.Name = "lblQuiz";
            this.lblQuiz.TabIndex = 1;
            this.lblQuiz.Text = "Quiz:";
            //
            // cmbQuiz
            //
            this.cmbQuiz.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuiz.FormattingEnabled = true;
            this.cmbQuiz.Location = new System.Drawing.Point(232, 8);
            this.cmbQuiz.Name = "cmbQuiz";
            this.cmbQuiz.Size = new System.Drawing.Size(230, 36);
            this.cmbQuiz.TabIndex = 2;
            this.cmbQuiz.SelectedIndexChanged += new System.EventHandler(this.cmbQuiz_SelectedIndexChanged);
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(474, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(160, 34);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // btnNew
            //
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(224, 165, 38);
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.btnNew.Location = new System.Drawing.Point(646, 9);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(120, 36);
            this.btnNew.TabIndex = 4;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            //
            // btnDelete
            //
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(184, 68, 47);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(184, 68, 47);
            this.btnDelete.Location = new System.Drawing.Point(776, 9);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 36);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // lvQuestions
            //
            this.lvQuestions.BackColor = System.Drawing.Color.White;
            this.lvQuestions.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colNo,
            this.colQuestion,
            this.colMarks,
            this.colOptions,
            this.colCorrect});
            this.lvQuestions.FullRowSelect = true;
            this.lvQuestions.GridLines = true;
            this.lvQuestions.HideSelection = false;
            this.lvQuestions.Location = new System.Drawing.Point(0, 56);
            this.lvQuestions.MultiSelect = false;
            this.lvQuestions.Name = "lvQuestions";
            this.lvQuestions.Size = new System.Drawing.Size(866, 175);
            this.lvQuestions.TabIndex = 6;
            this.lvQuestions.UseCompatibleStateImageBehavior = false;
            this.lvQuestions.View = System.Windows.Forms.View.Details;
            this.lvQuestions.SelectedIndexChanged += new System.EventHandler(this.lvQuestions_SelectedIndexChanged);
            //
            // colNo
            //
            this.colNo.Text = "#";
            this.colNo.Width = 40;
            //
            // colQuestion
            //
            this.colQuestion.Text = "Question";
            this.colQuestion.Width = 410;
            //
            // colMarks
            //
            this.colMarks.Text = "Marks";
            this.colMarks.Width = 75;
            //
            // colOptions
            //
            this.colOptions.Text = "Options";
            this.colOptions.Width = 85;
            //
            // colCorrect
            //
            this.colCorrect.Text = "Correct Answer";
            this.colCorrect.Width = 240;
            //
            // pnlForm
            //
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.txtOpt4);
            this.pnlForm.Controls.Add(this.rbOpt4);
            this.pnlForm.Controls.Add(this.txtOpt3);
            this.pnlForm.Controls.Add(this.rbOpt3);
            this.pnlForm.Controls.Add(this.txtOpt2);
            this.pnlForm.Controls.Add(this.rbOpt2);
            this.pnlForm.Controls.Add(this.txtOpt1);
            this.pnlForm.Controls.Add(this.rbOpt1);
            this.pnlForm.Controls.Add(this.lblOpts);
            this.pnlForm.Controls.Add(this.numMarks);
            this.pnlForm.Controls.Add(this.lblMarks);
            this.pnlForm.Controls.Add(this.txtQuestion);
            this.pnlForm.Controls.Add(this.lblQText);
            this.pnlForm.Location = new System.Drawing.Point(0, 242);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(866, 265);
            this.pnlForm.TabIndex = 7;
            //
            // lblQText
            //
            this.lblQText.AutoSize = true;
            this.lblQText.ForeColor = System.Drawing.Color.FromArgb(74, 90, 92);
            this.lblQText.Location = new System.Drawing.Point(12, 10);
            this.lblQText.Name = "lblQText";
            this.lblQText.TabIndex = 0;
            this.lblQText.Text = "Question Text";
            //
            // txtQuestion
            //
            this.txtQuestion.Location = new System.Drawing.Point(12, 38);
            this.txtQuestion.Multiline = true;
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.Size = new System.Drawing.Size(690, 56);
            this.txtQuestion.TabIndex = 1;
            //
            // lblMarks
            //
            this.lblMarks.AutoSize = true;
            this.lblMarks.ForeColor = System.Drawing.Color.FromArgb(74, 90, 92);
            this.lblMarks.Location = new System.Drawing.Point(722, 10);
            this.lblMarks.Name = "lblMarks";
            this.lblMarks.TabIndex = 2;
            this.lblMarks.Text = "Marks";
            //
            // numMarks
            //
            this.numMarks.Location = new System.Drawing.Point(722, 38);
            this.numMarks.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numMarks.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMarks.Name = "numMarks";
            this.numMarks.Size = new System.Drawing.Size(120, 34);
            this.numMarks.TabIndex = 3;
            this.numMarks.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblOpts
            //
            this.lblOpts.AutoSize = true;
            this.lblOpts.ForeColor = System.Drawing.Color.FromArgb(74, 90, 92);
            this.lblOpts.Location = new System.Drawing.Point(12, 102);
            this.lblOpts.Name = "lblOpts";
            this.lblOpts.TabIndex = 4;
            this.lblOpts.Text = "Multiple-Choice Options (select the correct answer)";
            //
            // rbOpt1
            //
            this.rbOpt1.AutoSize = true;
            this.rbOpt1.Location = new System.Drawing.Point(14, 134);
            this.rbOpt1.Name = "rbOpt1";
            this.rbOpt1.TabIndex = 5;
            this.rbOpt1.Text = "1.";
            this.rbOpt1.UseVisualStyleBackColor = true;
            //
            // txtOpt1
            //
            this.txtOpt1.Location = new System.Drawing.Point(62, 130);
            this.txtOpt1.Name = "txtOpt1";
            this.txtOpt1.Size = new System.Drawing.Size(350, 34);
            this.txtOpt1.TabIndex = 6;
            //
            // rbOpt2
            //
            this.rbOpt2.AutoSize = true;
            this.rbOpt2.Location = new System.Drawing.Point(438, 134);
            this.rbOpt2.Name = "rbOpt2";
            this.rbOpt2.TabIndex = 7;
            this.rbOpt2.Text = "2.";
            this.rbOpt2.UseVisualStyleBackColor = true;
            //
            // txtOpt2
            //
            this.txtOpt2.Location = new System.Drawing.Point(486, 130);
            this.txtOpt2.Name = "txtOpt2";
            this.txtOpt2.Size = new System.Drawing.Size(356, 34);
            this.txtOpt2.TabIndex = 8;
            //
            // rbOpt3
            //
            this.rbOpt3.AutoSize = true;
            this.rbOpt3.Location = new System.Drawing.Point(14, 184);
            this.rbOpt3.Name = "rbOpt3";
            this.rbOpt3.TabIndex = 9;
            this.rbOpt3.Text = "3.";
            this.rbOpt3.UseVisualStyleBackColor = true;
            //
            // txtOpt3
            //
            this.txtOpt3.Location = new System.Drawing.Point(62, 180);
            this.txtOpt3.Name = "txtOpt3";
            this.txtOpt3.Size = new System.Drawing.Size(350, 34);
            this.txtOpt3.TabIndex = 10;
            //
            // rbOpt4
            //
            this.rbOpt4.AutoSize = true;
            this.rbOpt4.Location = new System.Drawing.Point(438, 184);
            this.rbOpt4.Name = "rbOpt4";
            this.rbOpt4.TabIndex = 11;
            this.rbOpt4.Text = "4.";
            this.rbOpt4.UseVisualStyleBackColor = true;
            //
            // txtOpt4
            //
            this.txtOpt4.Location = new System.Drawing.Point(486, 180);
            this.txtOpt4.Name = "txtOpt4";
            this.txtOpt4.Size = new System.Drawing.Size(356, 34);
            this.txtOpt4.TabIndex = 12;
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(35, 54, 58);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.btnSave.Location = new System.Drawing.Point(0, 518);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(170, 38);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save Question";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // lblMessage
            //
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(186, 524);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(0, 28);
            this.lblMessage.TabIndex = 9;
            //
            // QuestionsControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(246, 243, 236);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.lvQuestions);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.cmbQuiz);
            this.Controls.Add(this.lblQuiz);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "QuestionsControl";
            this.Size = new System.Drawing.Size(931, 657);
            this.Load += new System.EventHandler(this.QuestionsControl_Load);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMarks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblQuiz;
        private System.Windows.Forms.ComboBox cmbQuiz;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.ListView lvQuestions;
        private System.Windows.Forms.ColumnHeader colNo;
        private System.Windows.Forms.ColumnHeader colQuestion;
        private System.Windows.Forms.ColumnHeader colMarks;
        private System.Windows.Forms.ColumnHeader colOptions;
        private System.Windows.Forms.ColumnHeader colCorrect;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblQText;
        private System.Windows.Forms.TextBox txtQuestion;
        private System.Windows.Forms.Label lblMarks;
        private System.Windows.Forms.NumericUpDown numMarks;
        private System.Windows.Forms.Label lblOpts;
        private System.Windows.Forms.RadioButton rbOpt1;
        private System.Windows.Forms.TextBox txtOpt1;
        private System.Windows.Forms.RadioButton rbOpt2;
        private System.Windows.Forms.TextBox txtOpt2;
        private System.Windows.Forms.RadioButton rbOpt3;
        private System.Windows.Forms.TextBox txtOpt3;
        private System.Windows.Forms.RadioButton rbOpt4;
        private System.Windows.Forms.TextBox txtOpt4;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblMessage;
    }
}
