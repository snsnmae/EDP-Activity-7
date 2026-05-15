// modified by my personal email account
using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace EventIS
{
    public class DashboardForm : Form
    {
        private readonly Color Violet = Color.FromArgb(94, 53, 177);
        private readonly Color VioletLight = Color.FromArgb(149, 117, 205);
        private readonly Color VioletPale = Color.FromArgb(237, 231, 246);
        private readonly Color VioletDark = Color.FromArgb(69, 39, 160);
        private readonly Color White = Color.White;
        private readonly Color Soft = Color.FromArgb(220, 210, 240);

        private string currentUser;
        private string currentRole;

        public DashboardForm(string firstName = "User", string role = "user")
        {
            currentUser = firstName;
            currentRole = role;
            InitializeComponent();
            LoadStats();
        }

        private void InitializeComponent()
        {
            this.Text = "EventIS — Dashboard";
            this.Size = new Size(800, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(250, 248, 255);

            // ── TOP NAV BAR ────────────────────────────────────────
            var navBar = new Panel
            {
                Size = new Size(800, 58),
                Location = new Point(0, 0),
                BackColor = Violet
            };

            navBar.Controls.Add(new Label
            {
                Text = "✦ EventIS",
                Font = new Font("Georgia", 14, FontStyle.Bold),
                ForeColor = White,
                AutoSize = true,
                Location = new Point(16, 16)
            });

            // Logout
            var btnLogout = new Button
            {
                Text = "Logout",
                Size = new Size(68, 28),
                Location = new Point(724, 15),
                BackColor = Color.FromArgb(183, 28, 28),
                ForeColor = White,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { this.Close(); Application.Restart(); };

            // About
            var btnAbout = NavBtn("ℹ About", 636, 15);
            btnAbout.Click += (s, e) => new AboutForm().ShowDialog();

            // Reports
            var btnReports = NavBtn("📊 Reports", 548, 15);
            btnReports.Click += (s, e) => new ReportGeneratorForm().ShowDialog();

            // Transactions (New Button)
            var btnTransactions = new Button
            {
                Text = "📝 Transactions",
                Size = new Size(110, 28),
                Location = new Point(434, 15),
                BackColor = Color.FromArgb(114, 73, 197),
                ForeColor = White,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnTransactions.FlatAppearance.BorderSize = 0;
            btnTransactions.FlatAppearance.MouseOverBackColor = VioletDark;
            btnTransactions.Click += BtnTransactions_Click;

            navBar.Controls.AddRange(new Control[] { btnReports, btnAbout, btnLogout, btnTransactions });

            // Users — admin only
            if (currentRole == "admin")
            {
                var btnUsers = NavBtn("👤 Users", 346, 15);
                btnUsers.Click += (s, e) => new UserManagementForm().ShowDialog();
                navBar.Controls.Add(btnUsers);
            }

            this.Controls.Add(navBar);

            // ── GREETING ───────────────────────────────────────────
            this.Controls.Add(new Label
            {
                Text = $"Good {GetTimeOfDay()}, {currentUser} ☀",
                Font = new Font("Georgia", 15, FontStyle.Bold),
                ForeColor = Violet,
                AutoSize = true,
                Location = new Point(24, 76)
            });
            this.Controls.Add(new Label
            {
                Text = DateTime.Now.ToString("dddd, MMMM dd yyyy"),
                Font = new Font("Segoe UI", 9),
                ForeColor = VioletLight,
                AutoSize = true,
                Location = new Point(26, 104)
            });

            // ── STAT CARDS ─────────────────────────────────────────
            string[] titles = { "Total Events", "Venues", "Organizers", "Attendees" };
            string[] icons = { "📅", "🏛", "👥", "🎟" };
            string[] tags = { "statEvents", "statVenues", "statOrgs", "statAttendees" };
            Color[] accents = { Violet, Color.FromArgb(123, 31, 162), Color.FromArgb(57, 73, 171), Color.FromArgb(173, 20, 87) };

            for (int i = 0; i < 4; i++)
                this.Controls.Add(MakeStatCard(icons[i], titles[i], accents[i], 36 + i * 184, 132, tags[i]));

            // ── RECENT EVENTS ──────────────────────────────────────
            this.Controls.Add(new Label
            {
                Text = "Recent Events",
                Font = new Font("Georgia", 12, FontStyle.Bold),
                ForeColor = Violet,
                AutoSize = true,
                Location = new Point(24, 266)
            });

            var grid = new DataGridView
            {
                Name = "gridRecent",
                Size = new Size(752, 230),
                Location = new Point(24, 292),
                BackgroundColor = White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9),
                GridColor = Soft,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Violet;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = VioletPale;
            grid.DefaultCellStyle.SelectionBackColor = VioletLight;
            grid.DefaultCellStyle.SelectionForeColor = White;
            this.Controls.Add(grid);
        }

        private void BtnTransactions_Click(object sender, EventArgs e)
        {
            TransactionForm transForm = new TransactionForm();
            transForm.ShowDialog();
            LoadStats(); // Refresh dashboard counts after closing
        }

        private Button NavBtn(string text, int x, int y)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(84, 28),
                Location = new Point(x, y),
                BackColor = Color.FromArgb(114, 73, 197),
                ForeColor = White,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = VioletDark;
            return b;
        }

        private Panel MakeStatCard(string icon, string title, Color accent, int x, int y, string tag)
        {
            var card = new Panel { Size = new Size(176, 100), Location = new Point(x, y), BackColor = White };
            var bar = new Panel { Size = new Size(176, 4), Location = new Point(0, 0), BackColor = accent };
            var lblIcon = new Label { Text = icon, Font = new Font("Segoe UI", 18), ForeColor = Violet, AutoSize = true, Location = new Point(12, 12) };
            var lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 8), ForeColor = VioletLight, AutoSize = true, Location = new Point(12, 56) };
            var lblCount = new Label { Text = "...", Name = tag, Font = new Font("Georgia", 20, FontStyle.Bold), ForeColor = Violet, AutoSize = true, Location = new Point(110, 26) };
            card.Controls.AddRange(new Control[] { bar, lblIcon, lblTitle, lblCount });
            return card;
        }

        private void LoadStats()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    SetStat("statEvents", conn, "SELECT COUNT(*) FROM eventDetails");
                    SetStat("statVenues", conn, "SELECT COUNT(*) FROM venues");
                    SetStat("statOrgs", conn, "SELECT COUNT(*) FROM organizers");
                    SetStat("statAttendees", conn, "SELECT COUNT(*) FROM attendees");
                }
                LoadRecentEvents();
            }
            catch { }
        }

        private void SetStat(string name, MySqlConnection conn, string sql)
        {
            var cmd = new MySqlCommand(sql, conn);
            SetStatDirect(name, cmd.ExecuteScalar()?.ToString() ?? "0");
        }

        private void SetStatDirect(string name, string value)
        {
            var ctrl = FindControlRecursive(this, name);
            if (ctrl != null) ctrl.Text = value;
        }

        private Control FindControlRecursive(Control parent, string name)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.Name == name) return c;
                var found = FindControlRecursive(c, name);
                if (found != null) return found;
            }
            return null;
        }

        private void LoadRecentEvents()
        {
            var grid = (DataGridView)FindControlRecursive(this, "gridRecent");
            if (grid == null) return;
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT e.eventName AS 'Event', e.eventDate AS 'Date', 
                                   v.venueName AS 'Venue', o.name AS 'Organizer'
                                   FROM eventDetails e
                                   JOIN venues v ON e.venueID = v.venueID
                                   JOIN organizers o ON e.organizerID = o.organizerID
                                   ORDER BY e.eventDate LIMIT 5";
                    var adapter = new MySqlDataAdapter(sql, conn);
                    var table = new DataTable();
                    adapter.Fill(table);
                    grid.DataSource = table;
                }
            }
            catch { }
        }

        private string GetTimeOfDay()
        {
            int h = DateTime.Now.Hour;
            return h < 12 ? "morning" : h < 18 ? "afternoon" : "evening";
        }
    }
}
