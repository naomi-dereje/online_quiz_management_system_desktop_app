using QuizMaster.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuizMaster.Models;

namespace QuizMaster.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 0;
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var f = new RegisterForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    txtId.Text = f.RegisteredId;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            string id = txtId.Text.Trim();

            if (id == "" || txtPassword.Text == "")
            {
                ShowError("Enter your ID and password.");
                return;
            }

            Role selectedRole;
            if (!Enum.TryParse(cmbRole.Text, out selectedRole))
            {
                ShowError("Select a valid role.");
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                var response = await Session.Api.LoginAsync(new LoginRequest
                {
                    Identifier = id,
                    Password = txtPassword.Text,
                    Role = selectedRole
                });

                if (response == null || !response.Success || response.User == null)
                {
                    ShowError(response != null && !string.IsNullOrEmpty(response.Message)
                        ? response.Message
                        : "Wrong ID or password. Please try again.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                var user = response.User;
                Session.CurrentUser = user;

                if (user.Role == Role.Lecturer)
                {
                    Hide();
                    using (var main = new LecturerMainForm()) { main.ShowDialog(); }
                    Session.CurrentUser = null;
                    txtPassword.Clear();
                    Show();
                }
                else if (user.Role == Role.Student)
                {
                    Hide();
                    using (var main = new StudentMainForm()) { main.ShowDialog(); }
                    Session.CurrentUser = null;
                    txtPassword.Clear();
                    Show();
                }
                else
                {
                    Hide();
                    using (var main = new DepartmentHeadMainForm()) { main.ShowDialog(); }
                    Session.CurrentUser = null;
                    txtPassword.Clear();
                    Show();
                }
            }
            catch (ApiException ex)
            {
                ShowError(ex.Message);
                txtPassword.Clear();
                txtPassword.Focus();
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
