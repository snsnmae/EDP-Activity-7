using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace EventIS
{
    public class LoginForm : Form
    {
        private Panel leftPanel, rightPanel;
        private Label lblWelcome, lblSubtitle, lblUsername, lblPassword, lblVersion;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin;
        private LinkLabel lnkForgot;

        private readonly Color Violet = Color.FromArgb(94, 53, 177);
        private readonly Color VioletLight = Color.FromArgb(149, 117, 205);
        private readonly Color VioletPale = Color.FromArgb(237, 231, 246);
        private readonly Color VioletDark = Color.FromArgb(69, 39, 160);
        private readonly Color White = Color.White;
        private readonly Color TextDark = Color.FromArgb(49, 27, 146);
        private readonly Color TextGray = Color.FromArgb(120, 110, 140);

        public LoginForm() { InitializeComponent(); }

        private void InitializeComponent()
        {
            this.Text = "EventIS — Login";
            this.Size = new Size(880, 540);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = White;

            // ── LEFT PANEL ─────────────────────────────────────────
            leftPanel = new Panel { Size = new Size(380, 540), Location = new Point(0, 0), BackColor = Violet };

            leftPanel.Controls.Add(new Label
            {
                Text = "✦ EventIS",
                Font = new Font("Georgia", 28, FontStyle.Bold),
                ForeColor = White,
                AutoSize = true,
                Location = new Point(70, 120)
            });
            leftPanel.Controls.Add(new Label
            {
                Text = "Event Information System",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(210, 200, 230),
                AutoSize = true,
                Location = new Point(95, 168)
            });
            leftPanel.Controls.Add(new Panel
            {
                Size = new Size(295, 3),
                Location = new Point(43, 200),
                BackColor = VioletLight
            });
            leftPanel.Controls.Add(new Label
            {
                Text = "Manage events, venues, organizers,\nand attendees all in one place.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(190, 180, 210),
                Size = new Size(300, 50),
                Location = new Point(40, 220),
                TextAlign = ContentAlignment.MiddleCenter
            });
            leftPanel.Controls.Add(new Label
            {
                Text = "© All rights reserved",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(160, 140, 190),
                AutoSize = true,
                Location = new Point(125, 480)
            });

            // ── RIGHT PANEL ────────────────────────────────────────
            rightPanel = new Panel { Size = new Size(500, 540), Location = new Point(380, 0), BackColor = White };

            rightPanel.Controls.Add(new Label
            {
                Text = "Welcome back",
                Font = new Font("Georgia", 22, FontStyle.Bold),
                ForeColor = Violet,
                AutoSize = true,
                Location = new Point(60, 80)
            });
            rightPanel.Controls.Add(new Label
            {
                Text = "Sign in to continue",
                Font = new Font("Segoe UI", 10),
                ForeColor = TextGray,
                AutoSize = true,
                Location = new Point(63, 118)
            });

            // 1. Username
            lblUsername = MakeLabel("Username", 60, 170);
            txtUsername = MakeTextBox(60, 195, "Enter your username");

            // 2. Password (This one line handles everything via the 'true' parameter)
            lblPassword = MakeLabel("Password", 60, 250);
            txtPassword = MakeTextBox(60, 275, "Enter your password", true);



                btnLogin = new Button
            {
                Text = "SIGN IN",
                Size = new Size(380, 48),
                Location = new Point(60, 340),
                BackColor = Violet,
                ForeColor = White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = VioletDark;
            btnLogin.Click += BtnLogin_Click;

            lnkForgot = new LinkLabel
            {
                Text = "Forgot password?",
                Font = new Font("Segoe UI", 9),
                Location = new Point(60, 405),
                AutoSize = true,
                LinkColor = Violet,
                ActiveLinkColor = VioletLight
            };
            lnkForgot.Click += (s, e) =>
            {
                this.Hide();
                new PasswordRecoveryForm().ShowDialog();
                this.Show();
            };

            rightPanel.Controls.AddRange(new Control[]
            {
                lblUsername, txtUsername, lblPassword, txtPassword, btnLogin, lnkForgot
            });

            this.Controls.Add(leftPanel);
            this.Controls.Add(rightPanel);
        }

        private Label MakeLabel(string text, int x, int y) =>
            new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Violet,
                AutoSize = true,
                Location = new Point(x, y)
            };

        private TextBox MakeTextBox(int x, int y, string placeholder, bool isPassword = false)
        {
            var tb = new TextBox
            {
                Size = new Size(380, 36),
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 11),
                BackColor = VioletPale,
                ForeColor = Color.Gray,
                BorderStyle = BorderStyle.FixedSingle,
                Text = placeholder
            };

            // When clicking into the box
            tb.GotFocus += (s, e) => {
                if (tb.Text == placeholder)
                {
                    tb.Text = "";
                    tb.ForeColor = TextDark;
                    tb.BackColor = White;
                    if (isPassword) tb.PasswordChar = '●'; // Start masking
                }
            };

            // When clicking away
            tb.LostFocus += (s, e) => {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.PasswordChar = '\0'; // Stop masking so placeholder is visible
                    tb.Text = placeholder;
                    tb.ForeColor = Color.Gray;
                    tb.BackColor = VioletPale;
                }
            };
            return tb;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // Check if the text is empty OR still matches the placeholder
            string user = (txtUsername.Text == "Enter your username") ? "" : txtUsername.Text.Trim();
            string pass = (txtPassword.Text == "Enter your password") ? "" : txtPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter username and password.", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT userID, firstName, lastName, role, isActive FROM users " +
                                 "WHERE username = @u AND password = @p LIMIT 1";
                    var cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@u", user);
                    cmd.Parameters.AddWithValue("@p", pass);

                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            if (Convert.ToInt32(rdr["isActive"]) == 0)
                            {
                                MessageBox.Show("Your account is inactive.\nPlease contact the administrator.",
                                    "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            string firstName = rdr["firstName"]?.ToString() ?? user;
                            string role = rdr["role"]?.ToString() ?? "user";
                            this.Hide();
                            new DashboardForm(firstName, role).ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.", "Login Failed",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch
            {
                // Offline fallback
                if (user == "admin" && pass == "admin123")
                {
                    this.Hide();
                    new DashboardForm("Kristine", "admin").ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Could not connect to database.\n\nOffline demo:\nUsername: admin / Password: admin123",
                        "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}