using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace EventIS
{
    public class TransactionForm : Form
    {
        private readonly Color Violet = Color.FromArgb(94, 53, 177);
        private readonly Color BG_Color = Color.FromArgb(245, 245, 250);

        private ComboBox cboBookingAttendee;
        private ComboBox cboBookingEvent;
        private DateTimePicker dtpBookingDate;

        public TransactionForm() { InitializeComponent(); }

        private void InitializeComponent()
        {
            this.Text = "EventIS — Primary Transactions";
            this.Size = new Size(950, 700);
            this.BackColor = BG_Color;
            this.StartPosition = FormStartPosition.CenterParent;

            TabControl tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(15, 10) };
            tabs.TabPages.Add(CreateAttendeeTab());
            tabs.TabPages.Add(CreateBookingTab());
            tabs.TabPages.Add(CreateVenueTab());

            // Scalability: Refresh lists whenever the user switches to the Booking tab
            tabs.SelectedIndexChanged += (s, e) => {
                if (tabs.SelectedTab.Text.Contains("Booking")) RefreshBookingData();
            };

            this.Controls.Add(tabs);
        }

        private TabPage CreateAttendeeTab()
        {
            TabPage page = new TabPage("👤 New Attendee") { BackColor = BG_Color };
            Panel card = CreateCard(850, 500);

            Label lblTitle = new Label { Text = "Attendee Registration", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Violet, Location = new Point(30, 30), AutoSize = true };

            TextBox txtFirst = AddInputWithLabel(card, "FIRST NAME", 30, 130, 380);
            TextBox txtLast = AddInputWithLabel(card, "LAST NAME", 440, 130, 380);

            Button btnAdd = new Button
            {
                Text = "Register Attendee",
                Location = new Point(30, 240),
                Size = new Size(220, 50),
                BackColor = Violet,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            btnAdd.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtFirst.Text)) return;
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("registerAttendee", conn) { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("fName", txtFirst.Text.Trim());
                    cmd.Parameters.AddWithValue("lName", txtLast.Text.Trim());
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Attendee successfully added!");
                    txtFirst.Clear(); txtLast.Clear();
                }
            };

            card.Controls.AddRange(new Control[] { lblTitle, btnAdd });
            page.Controls.Add(card);
            return page;
        }

        private TabPage CreateBookingTab()
        {
            TabPage page = new TabPage("🎟 Event Booking") { BackColor = BG_Color };
            Panel card = CreateCard(850, 500);

            Label lblTitle = new Label { Text = "Transaction: Book Event", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Violet, Location = new Point(30, 30), AutoSize = true };

            cboBookingAttendee = AddComboWithLabel(card, "SELECT ATTENDEE", 30, 130, 380);
            cboBookingEvent = AddComboWithLabel(card, "SELECT EVENT", 440, 130, 380);

            // Added Date Transaction logic
            Label lblDate = new Label { Text = "BOOKING DATE", Location = new Point(30, 210), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray };
            dtpBookingDate = new DateTimePicker { Location = new Point(30, 235), Width = 380, Font = new Font("Segoe UI", 11) };
            card.Controls.AddRange(new Control[] { lblDate, dtpBookingDate });

            RefreshBookingData();

            Button btnBook = new Button
            {
                Text = "Complete Transaction",
                Location = new Point(30, 320),
                Size = new Size(220, 50),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            btnBook.Click += (s, e) => {
                if (cboBookingAttendee.SelectedValue == null) return;
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO bookings (eventID, attendeeID, bookingDate) VALUES (@eid, @aid, @date)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@eid", cboBookingEvent.SelectedValue);
                    cmd.Parameters.AddWithValue("@aid", cboBookingAttendee.SelectedValue);
                    cmd.Parameters.AddWithValue("@date", dtpBookingDate.Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Booking transaction saved!");
                }
            };

            card.Controls.AddRange(new Control[] { lblTitle, btnBook });
            page.Controls.Add(card);
            return page;
        }

        private TabPage CreateVenueTab()
        {
            TabPage page = new TabPage("🏛 Add Venue") { BackColor = BG_Color };
            Panel card = CreateCard(850, 500);

            Label lblTitle = new Label { Text = "Venue Setup", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Violet, Location = new Point(30, 30), AutoSize = true };

            TextBox txtName = AddInputWithLabel(card, "VENUE NAME", 30, 130, 790);
            TextBox txtLoc = AddInputWithLabel(card, "LOCATION", 30, 220, 450);
            TextBox txtCap = AddInputWithLabel(card, "CAPACITY", 510, 220, 310);

            Button btnSave = new Button
            {
                Text = "Save Venue",
                Location = new Point(30, 320),
                Size = new Size(180, 50),
                BackColor = Violet,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            btnSave.Click += (s, e) => {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO venues (venueName, location, capacity) VALUES (@n, @l, @c)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@l", txtLoc.Text);
                    cmd.Parameters.AddWithValue("@c", txtCap.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Venue transaction complete!");
                }
            };

            card.Controls.AddRange(new Control[] { lblTitle, btnSave });
            page.Controls.Add(card);
            return page;
        }

        private void RefreshBookingData()
        {
            if (cboBookingAttendee == null) return;
            LoadCombo(cboBookingAttendee, "SELECT attendeeID, CONCAT(firstName, ' ', lastName) FROM attendees ORDER BY attendeeID DESC");
            LoadCombo(cboBookingEvent, "SELECT eventID, eventName FROM eventdetails");
        }

        private void LoadCombo(ComboBox cbo, string query)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbo.DataSource = null;
                cbo.DataSource = dt;
                cbo.DisplayMember = dt.Columns[1].ColumnName;
                cbo.ValueMember = dt.Columns[0].ColumnName;
            }
        }

        private Panel CreateCard(int w, int h) => new Panel { Size = new Size(w, h), Location = new Point(40, 40), BackColor = Color.White };
        private TextBox AddInputWithLabel(Panel p, string labelText, int x, int y, int w)
        {
            p.Controls.Add(new Label { Text = labelText, Location = new Point(x, y - 25), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, AutoSize = true });
            TextBox txt = new TextBox { Location = new Point(x, y), Width = w, Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(txt); return txt;
        }
        private ComboBox AddComboWithLabel(Panel p, string labelText, int x, int y, int w)
        {
            p.Controls.Add(new Label { Text = labelText, Location = new Point(x, y - 25), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, AutoSize = true });
            ComboBox cbo = new ComboBox { Location = new Point(x, y), Width = w, Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            p.Controls.Add(cbo); return cbo;
        }
    }
}