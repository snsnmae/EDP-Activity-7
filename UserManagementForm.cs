using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace EventIS
{
    public class UserManagementForm : Form
    {
        // ── Palette ────────────────────────────────────────────────
        private readonly Color Violet = Color.FromArgb(94, 53, 177);
        private readonly Color VioletLight = Color.FromArgb(149, 117, 205);
        private readonly Color VioletPale = Color.FromArgb(237, 231, 246);
        private readonly Color White = Color.White;
        private readonly Color Green = Color.FromArgb(56, 142, 60);
        private readonly Color Red = Color.FromArgb(183, 28, 28);
        private readonly Color Orange = Color.FromArgb(245, 124, 0);
        private readonly Color Blue = Color.FromArgb(25, 118, 210);

        private const string COL_ACTIONS = "colActions";

        // ── Fixed Y positions ──────────────────────────────────────
        private const int Y_FIRST = 66;
        private const int Y_LAST = 102;
        private const int Y_USERNAME = 138;
        private const int Y_EMAIL = 174;
        private const int Y_PASSWORD = 210;
        private const int Y_HINT = 244;   // hint label below password (Add only)
        private const int Y_ROLE_ADD = 282;
        private const int Y_ROLE_EDIT = 210;
        private const int Y_ACTIVE_ADD = 318;
        private const int Y_ACTIVE_EDIT = 246;
        private const int Y_BTNS_ADD = 360;
        private const int Y_BTNS_EDIT = 284;

        // ── Controls ───────────────────────────────────────────────
        private DataGridView grid;
        private TextBox txtSearch;
        private Label lblStatus;

        // ── Overlay: Edit Panel ────────────────────────────────────
        private Panel pnlEditOverlay;
        private Panel pnlEditCard;
        private Label lblEditTitle;
        private TextBox edtFirst, edtLast, edtUsername, edtEmail, edtPassword;
        private Label lblPasswordField, lblPasswordHint;
        private ComboBox edtRole;
        private Label lblRoleField;
        private CheckBox edtActive;
        private Button btnSaveEdit, btnCancelEdit;
        private string editingUserID;

        // ── Overlay: Confirm Panel ─────────────────────────────────
        private Panel pnlConfirmOverlay;
        private Label lblConfirmMsg;
        private string confirmUserID;
        private string confirmStatus;

        public UserManagementForm()
        {
            InitializeComponent();
            BuildEditPanel();
            BuildConfirmPanel();
            LoadUsers();
        }

        // ════════════════════════════════════════════════════════════
        //  MAIN FORM
        // ════════════════════════════════════════════════════════════
        private void InitializeComponent()
        {
            this.Text = "User Management";
            this.Size = new Size(900, 590);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(250, 248, 255);

            var header = new Panel { Size = new Size(900, 58), Location = new Point(0, 0), BackColor = Violet };
            header.Controls.Add(new Label
            {
                Text = "✦ User Management",
                Font = new Font("Georgia", 13, FontStyle.Bold),
                ForeColor = White,
                AutoSize = true,
                Location = new Point(18, 16)
            });
            this.Controls.Add(header);

            var toolbar = new Panel { Size = new Size(900, 52), Location = new Point(0, 58), BackColor = White };
            toolbar.Controls.Add(new Label
            {
                Text = "🔍 Search:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Violet,
                AutoSize = true,
                Location = new Point(12, 16)
            });

            txtSearch = new TextBox
            {
                Size = new Size(200, 26),
                Location = new Point(88, 13),
                Font = new Font("Segoe UI", 9),
                BackColor = VioletPale,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += (s, e) => LoadUsers(txtSearch.Text.Trim());

            var btnAdd = MakeBtn("➕ Add", Violet, new Point(300, 11), 90);
            btnAdd.Click += (s, e) => OpenAddMode();

            toolbar.Controls.AddRange(new Control[] { txtSearch, btnAdd });
            this.Controls.Add(toolbar);

            lblStatus = new Label
            {
                Text = "Loading...",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = VioletLight,
                AutoSize = true,
                Location = new Point(18, 118)
            };
            this.Controls.Add(lblStatus);

            grid = new DataGridView
            {
                Size = new Size(862, 390),
                Location = new Point(18, 138),
                BackgroundColor = White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                ReadOnly = true,
                EditMode = DataGridViewEditMode.EditProgrammatically,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9),
                GridColor = Color.FromArgb(220, 210, 240),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                DefaultCellStyle = { SelectionBackColor = VioletPale, SelectionForeColor = Color.Black }
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Violet;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;
            grid.CellFormatting += Grid_CellFormatting;
            grid.CellClick += Grid_CellClick;
            grid.CellPainting += Grid_CellPainting;
            grid.DataBindingComplete += Grid_DataBindingComplete;
            this.Controls.Add(grid);
        }

        // ════════════════════════════════════════════════════════════
        //  DATA BINDING COMPLETE
        // ════════════════════════════════════════════════════════════
        private void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (grid.Columns["userID"] != null)
                grid.Columns["userID"].Visible = false;

            EnsureActionsColumn();
            ApplyRowColors();
            grid.ClearSelection();
        }

        private void ApplyRowColors()
        {
            for (int i = 0; i < grid.Rows.Count; i++)
            {
                Color bg = (i % 2 == 0) ? White : VioletPale;
                grid.Rows[i].DefaultCellStyle.BackColor = bg;
                grid.Rows[i].DefaultCellStyle.SelectionBackColor = bg;
                grid.Rows[i].DefaultCellStyle.SelectionForeColor = Color.Black;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  ACTIONS COLUMN
        // ════════════════════════════════════════════════════════════
        private void EnsureActionsColumn()
        {
            if (grid.Columns[COL_ACTIONS] != null) return;
            var col = new DataGridViewTextBoxColumn
            {
                Name = COL_ACTIONS,
                HeaderText = "Actions",
                ReadOnly = true,
                Width = 210,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            grid.Columns.Add(col);
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (grid.Columns[e.ColumnIndex]?.Name != COL_ACTIONS) return;

            e.PaintBackground(e.ClipBounds, false);
            Color rowBg = (e.RowIndex % 2 == 0) ? White : VioletPale;
            using (var brush = new SolidBrush(rowBg))
                e.Graphics.FillRectangle(brush, e.CellBounds);

            string status = grid.Rows[e.RowIndex].Cells["Status"].Value?.ToString();
            string role = grid.Rows[e.RowIndex].Cells["role"].Value?.ToString();

            bool active = status == "Active";
            string username = grid.Rows[e.RowIndex].Cells["username"].Value?.ToString();
            bool isSystemAdmin = username == "admin";

            var font = new Font("Segoe UI", 8, FontStyle.Bold);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            var editRect = new Rectangle(e.CellBounds.X + 4, e.CellBounds.Y + 4, 92, e.CellBounds.Height - 8);
            using (var brush = new SolidBrush(Blue))
                e.Graphics.FillRectangle(brush, editRect);
            e.Graphics.DrawString("✏  Edit", font, Brushes.White, editRect, sf);

            var toggleRect = new Rectangle(e.CellBounds.X + 104, e.CellBounds.Y + 4, 102, e.CellBounds.Height - 8);

            Color toggleColor;
            string toggleText;

            if (isSystemAdmin)
            {
                toggleColor = Color.Gray;
                toggleText = "🔒 Protected";
            }
            else
            {
                toggleColor = active ? Orange : Green;
                toggleText = active ? "⏸  Deactivate" : "▶  Activate";
            }

            using (var brush = new SolidBrush(toggleColor))
                e.Graphics.FillRectangle(brush, toggleRect);

            e.Graphics.DrawString(toggleText, font, Brushes.White, toggleRect, sf);

            font.Dispose();
            e.Handled = true;
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (grid.Columns[e.ColumnIndex]?.Name != COL_ACTIONS) return;

            var mousePos = grid.PointToClient(Cursor.Position);
            var cellBounds = grid.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            var editRect = new Rectangle(cellBounds.X + 4, cellBounds.Y + 4, 92, cellBounds.Height - 8);
            var toggleRect = new Rectangle(cellBounds.X + 104, cellBounds.Y + 4, 102, cellBounds.Height - 8);

            string id = grid.Rows[e.RowIndex].Cells["userID"].Value?.ToString();
            string status = grid.Rows[e.RowIndex].Cells["Status"].Value?.ToString();
            string role = grid.Rows[e.RowIndex].Cells["role"].Value?.ToString();

            string username = grid.Rows[e.RowIndex].Cells["username"].Value?.ToString();
            bool isSystemAdmin = username == "admin";

            if (editRect.Contains(mousePos))
                ShowEditPanel(id, isAdd: false);
            else if (toggleRect.Contains(mousePos))
            {
                if (isSystemAdmin)
                {
                    MessageBox.Show(
                        "System administrator accounts cannot be deactivated.",
                        "Protected Account",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                ShowConfirmPanel(id, status);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  GRID DATA
        // ════════════════════════════════════════════════════════════
        private void LoadUsers(string search = "")
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"SELECT userID, username, firstName, lastName, email, role,
                                          CASE WHEN isActive=1 THEN 'Active' ELSE 'Inactive' END AS Status
                                   FROM users
                                   WHERE username  LIKE @s OR firstName LIKE @s
                                      OR lastName  LIKE @s OR email     LIKE @s
                                   ORDER BY userID";
                    var adapter = new MySqlDataAdapter(sql, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@s", $"%{search}%");
                    var table = new DataTable();
                    adapter.Fill(table);
                    grid.DataSource = table;
                    lblStatus.Text = $"✔  {table.Rows.Count} user(s) found";
                    lblStatus.ForeColor = Green;
                }
            }
            catch
            {
                lblStatus.Text = "⚠  Database offline.";
                lblStatus.ForeColor = Red;
            }
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var col = grid.Columns[e.ColumnIndex];
            if (col?.Name == "Status" && e.Value != null)
            {
                e.CellStyle.ForeColor = e.Value.ToString() == "Active" ? Green : Red;
                e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  EDIT OVERLAY PANEL
        // ════════════════════════════════════════════════════════════
        private void BuildEditPanel()
        {
            pnlEditOverlay = new Panel
            {
                Size = this.ClientSize,
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(120, 30, 10, 60),
                Visible = false
            };
            pnlEditOverlay.Click += (s, e) => HideEditPanel();

            pnlEditCard = new Panel
            {
                Size = new Size(420, 360),
                BackColor = White,
                Location = new Point((this.ClientSize.Width - 420) / 2,
                                       (this.ClientSize.Height - 360) / 2)
            };
            pnlEditCard.Click += (s, e) => { };

            // Card header
            var cardHeader = new Panel { Size = new Size(420, 52), Location = new Point(0, 0), BackColor = Violet };
            lblEditTitle = new Label
            {
                Text = "✦ Edit User",
                Font = new Font("Georgia", 12, FontStyle.Bold),
                ForeColor = White,
                AutoSize = true,
                Location = new Point(16, 14)
            };
            var btnClose = new Button
            {
                Text = "✕",
                Size = new Size(32, 32),
                Location = new Point(374, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(120, 255, 255, 255),
                ForeColor = White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => HideEditPanel();
            cardHeader.Controls.AddRange(new Control[] { lblEditTitle, btnClose });

            // Standard fields
            edtFirst = MakeField(pnlEditCard, "First Name:", Y_FIRST);
            edtLast = MakeField(pnlEditCard, "Last Name:", Y_LAST);
            edtUsername = MakeField(pnlEditCard, "Username:", Y_USERNAME);
            edtEmail = MakeField(pnlEditCard, "Email:", Y_EMAIL);

            // ── Password row (Add mode only) ──────────────────────
            lblPasswordField = MakeLabel(pnlEditCard, "Password:", Y_PASSWORD);
            edtPassword = MakeFieldRaw(pnlEditCard, Y_PASSWORD);
            edtPassword.ReadOnly = true;      // admin sees it, can't change it
            edtPassword.BackColor = Color.FromArgb(255, 245, 200);   // soft yellow — read-only feel
            edtPassword.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            // ── Hint label below password ─────────────────────────
            lblPasswordHint = new Label
            {
                Text = "⚠  The user will be required to change this password on their first login.",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.FromArgb(180, 100, 0),
                Size = new Size(380, 34),
                Location = new Point(16, Y_HINT),
                Visible = false
            };
            pnlEditCard.Controls.Add(lblPasswordHint);

            // ── Role dropdown ─────────────────────────────────────
            lblRoleField = MakeLabel(pnlEditCard, "Role:", Y_ROLE_EDIT);
            edtRole = new ComboBox
            {
                Size = new Size(256, 26),
                Location = new Point(146, Y_ROLE_EDIT),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9),
                BackColor = VioletPale
            };
            edtRole.Items.AddRange(new[] { "admin", "user" });
            edtRole.SelectedIndex = 1;
            pnlEditCard.Controls.Add(edtRole);

            // ── Active checkbox ───────────────────────────────────
            edtActive = new CheckBox
            {
                Text = "Account is Active",
                Font = new Font("Segoe UI", 9),
                ForeColor = Violet,
                Location = new Point(146, Y_ACTIVE_EDIT),
                Checked = true,
                AutoSize = true
            };
            pnlEditCard.Controls.Add(edtActive);

            // ── Save / Cancel buttons ─────────────────────────────
            btnSaveEdit = MakeBtn("💾 Save Changes", Violet, new Point(16, Y_BTNS_EDIT), 160);
            btnSaveEdit.Click += EditPanel_Save;

            btnCancelEdit = MakeBtn("Cancel", Color.FromArgb(200, 180, 230), new Point(186, Y_BTNS_EDIT), 90);
            btnCancelEdit.ForeColor = Violet;
            btnCancelEdit.Click += (s, e) => HideEditPanel();

            pnlEditCard.Controls.Add(cardHeader);
            pnlEditCard.Controls.Add(btnSaveEdit);
            pnlEditCard.Controls.Add(btnCancelEdit);

            pnlEditOverlay.Controls.Add(pnlEditCard);
            this.Controls.Add(pnlEditOverlay);
            pnlEditOverlay.BringToFront();
        }

        // ── Generate a default password ────────────────────────────
        private string GenerateDefaultPassword()
        {
            // Format: "User@" + 4 random digits  e.g.  User@4821
            var rng = new Random();
            int digits = rng.Next(1000, 9999);
            return $"User@{digits}";
        }

        private void ShowEditPanel(string userID, bool isAdd)
        {
            editingUserID = userID;

            edtFirst.Text = "";
            edtLast.Text = "";
            edtUsername.Text = "";
            edtEmail.Text = "";
            edtRole.SelectedIndex = 1;
            edtActive.Checked = true;

            lblEditTitle.Text = isAdd ? "✦ Add New User" : "✦ Edit User";

            // Show / hide password row and hint
            lblPasswordField.Visible = isAdd;
            edtPassword.Visible = isAdd;
            lblPasswordHint.Visible = isAdd;

            if (isAdd)
                edtPassword.Text = GenerateDefaultPassword();   // auto-fill default password
            else
                edtPassword.Text = "";

            // Reposition controls absolutely based on mode
            int yRole = isAdd ? Y_ROLE_ADD : Y_ROLE_EDIT;
            int yActive = isAdd ? Y_ACTIVE_ADD : Y_ACTIVE_EDIT;
            int yBtns = isAdd ? Y_BTNS_ADD : Y_BTNS_EDIT;

            lblRoleField.Location = new Point(16, yRole + 4);
            edtRole.Location = new Point(146, yRole);
            edtActive.Location = new Point(146, yActive);
            btnSaveEdit.Location = new Point(16, yBtns);
            btnCancelEdit.Location = new Point(186, yBtns);

            int cardHeight = yBtns + 52;
            pnlEditCard.Size = new Size(420, cardHeight);
            pnlEditCard.Location = new Point(
                (this.ClientSize.Width - 420) / 2,
                (this.ClientSize.Height - cardHeight) / 2);

            if (!isAdd && userID != null)
            {
                try
                {
                    using (var conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        var cmd = new MySqlCommand("SELECT * FROM users WHERE userID=@id", conn);
                        cmd.Parameters.AddWithValue("@id", userID);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                edtFirst.Text = rdr["firstName"].ToString();
                                edtLast.Text = rdr["lastName"].ToString();
                                edtUsername.Text = rdr["username"].ToString();
                                edtEmail.Text = rdr["email"].ToString();
                                edtRole.Text = rdr["role"].ToString();
                                edtActive.Checked = Convert.ToInt32(rdr["isActive"]) == 1;
                            }
                        }
                    }
                }
                catch { }
            }

            pnlEditOverlay.Size = this.ClientSize;
            pnlEditOverlay.Visible = true;
            pnlEditOverlay.BringToFront();
            edtFirst.Focus();
        }

        private void HideEditPanel()
        {
            pnlEditOverlay.Visible = false;
            grid.ClearSelection();
            grid.Invalidate();
        }

        private void EditPanel_Save(object sender, EventArgs e)
        {
            if (edtFirst.Text.Trim() == "" || edtUsername.Text.Trim() == "" || edtEmail.Text.Trim() == "")
            {
                MessageBox.Show("First Name, Username, and Email are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    if (editingUserID == null) // ── Add ──
                    {
                        string defaultPw = edtPassword.Text;   // already generated

                        var cmd = new MySqlCommand(
                            "INSERT INTO users (firstName,lastName,username,email,password,role,isActive,mustChangePassword) " +
                            "VALUES (@fn,@ln,@un,@em,@pw,@ro,@ac,1)", conn);
                        cmd.Parameters.AddWithValue("@fn", edtFirst.Text.Trim());
                        cmd.Parameters.AddWithValue("@ln", edtLast.Text.Trim());
                        cmd.Parameters.AddWithValue("@un", edtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@em", edtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@pw", defaultPw);
                        cmd.Parameters.AddWithValue("@ro", edtRole.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ac", edtActive.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();

                        // Show the admin the generated password before closing
                        MessageBox.Show(
                            $"User created successfully!\n\n" +
                            $"Default password:  {defaultPw}\n\n" +
                            "The user will be prompted to change it on first login.",
                            "User Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else // ── Edit ──
                    {
                        if (!edtActive.Checked && edtRole.SelectedItem.ToString() == "admin")
                        {
                            var confirm = MessageBox.Show(
                                "You are about to deactivate an admin account. Are you sure?",
                                "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                            if (confirm == DialogResult.No) return;
                        }

                        var cmd = new MySqlCommand(
                            "UPDATE users SET firstName=@fn,lastName=@ln,username=@un," +
                            "email=@em,role=@ro,isActive=@ac WHERE userID=@id", conn);
                        cmd.Parameters.AddWithValue("@fn", edtFirst.Text.Trim());
                        cmd.Parameters.AddWithValue("@ln", edtLast.Text.Trim());
                        cmd.Parameters.AddWithValue("@un", edtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@em", edtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@ro", edtRole.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ac", edtActive.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@id", editingUserID);
                        cmd.ExecuteNonQuery();
                    }
                }
                HideEditPanel();
                LoadUsers(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving user:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  CONFIRM OVERLAY PANEL
        // ════════════════════════════════════════════════════════════
        private void BuildConfirmPanel()
        {
            pnlConfirmOverlay = new Panel
            {
                Size = this.ClientSize,
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(120, 30, 10, 60),
                Visible = false
            };

            var card = new Panel
            {
                Size = new Size(360, 200),
                BackColor = White,
                Location = new Point((this.ClientSize.Width - 360) / 2,
                                       (this.ClientSize.Height - 200) / 2)
            };

            var strip = new Panel { Size = new Size(360, 48), Location = new Point(0, 0), BackColor = Orange };
            strip.Controls.Add(new Label
            {
                Text = "⚠  Confirm Action",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = White,
                AutoSize = true,
                Location = new Point(14, 14)
            });

            lblConfirmMsg = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(60, 40, 80),
                Size = new Size(328, 44),
                Location = new Point(16, 60),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var btnYes = MakeBtn("✔  Yes, proceed", Green, new Point(16, 140), 150);
            btnYes.Click += (s, e) =>
            {
                pnlConfirmOverlay.Visible = false;
                ExecuteToggle(confirmUserID, confirmStatus);
            };

            var btnNo = MakeBtn("✕  Cancel", Color.FromArgb(200, 180, 230), new Point(176, 140), 90);
            btnNo.ForeColor = Violet;
            btnNo.Click += (s, e) =>
            {
                pnlConfirmOverlay.Visible = false;
                grid.ClearSelection();
                grid.Invalidate();
            };

            card.Controls.Add(strip);
            card.Controls.Add(lblConfirmMsg);
            card.Controls.Add(btnYes);
            card.Controls.Add(btnNo);

            pnlConfirmOverlay.Controls.Add(card);
            this.Controls.Add(pnlConfirmOverlay);
            pnlConfirmOverlay.BringToFront();
        }

        private void ShowConfirmPanel(string userID, string currentStatus)
        {
            confirmUserID = userID;
            confirmStatus = currentStatus;

            string action = currentStatus == "Active" ? "deactivate" : "activate";
            lblConfirmMsg.Text =
                $"Are you sure you want to {action} this account?\nThis will change the user's access immediately.";

            var card = (Panel)pnlConfirmOverlay.Controls[0];
            var strip = (Panel)card.Controls[0];
            strip.BackColor = currentStatus == "Active" ? Orange : Green;

            pnlConfirmOverlay.Size = this.ClientSize;
            pnlConfirmOverlay.Visible = true;
            pnlConfirmOverlay.BringToFront();
        }

        private void ExecuteToggle(string userID, string currentStatus)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    int newVal = currentStatus == "Active" ? 0 : 1;
                    var cmd = new MySqlCommand("UPDATE users SET isActive=@v WHERE userID=@id", conn);
                    cmd.Parameters.AddWithValue("@v", newVal);
                    cmd.Parameters.AddWithValue("@id", userID);
                    cmd.ExecuteNonQuery();
                }
                LoadUsers(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenAddMode() => ShowEditPanel(null, isAdd: true);

        // ════════════════════════════════════════════════════════════
        //  SHARED HELPERS
        // ════════════════════════════════════════════════════════════
        private Button MakeBtn(string text, Color color, Point loc, int width)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(width, 30),
                Location = loc,
                BackColor = color,
                ForeColor = White,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private TextBox MakeField(Panel parent, string labelText, int y)
        {
            MakeLabel(parent, labelText, y);
            return MakeFieldRaw(parent, y);
        }

        private TextBox MakeFieldRaw(Panel parent, int y)
        {
            var tb = new TextBox
            {
                Size = new Size(256, 26),
                Location = new Point(146, y),
                Font = new Font("Segoe UI", 9),
                BackColor = VioletPale,
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(tb);
            return tb;
        }

        private Label MakeLabel(Panel parent, string text, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Violet,
                AutoSize = true,
                Location = new Point(16, y + 4)
            };
            parent.Controls.Add(lbl);
            return lbl;
        }
    }
}