using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Excel = Microsoft.Office.Interop.Excel;
using System.Collections.Generic;
using System.IO;

namespace EventIS
{
    public class ReportGeneratorForm : Form
    {
        private readonly Color ThemeViolet = Color.FromArgb(94, 53, 177);
        private readonly Color ThemeGreen = Color.FromArgb(46, 125, 50);
        private ComboBox cboReportType;
        private DataGridView dgvReports;
        private Button btnRun, btnExport;

        public ReportGeneratorForm() { InitializeComponent(); }

        private void InitializeComponent()
        {
            this.Text = "EventBook Analytics Portal";
            this.Size = new Size(1100, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = ThemeViolet };
            pnlHeader.Controls.Add(new Label { Text = "EventBook Analytics Portal", ForeColor = Color.White, Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(25, 20), AutoSize = true });

            Panel pnlOps = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.White };
            cboReportType = new ComboBox { Location = new Point(25, 30), Width = 350, Font = new Font("Segoe UI", 12), DropDownStyle = ComboBoxStyle.DropDownList };
            cboReportType.Items.AddRange(new string[] { "Upcoming Events", "Past Schedules", "Venue Utilization" });
            cboReportType.SelectedIndex = 0;

            btnRun = CreateBtn("Generate Preview", 400, ThemeViolet);
            btnRun.Click += (s, e) => LoadData();

            btnExport = CreateBtn("Export & Visualize", 620, ThemeGreen);
            btnExport.Click += BtnExport_Click;

            pnlOps.Controls.AddRange(new Control[] { cboReportType, btnRun, btnExport });
            dgvReports = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            this.Controls.Add(dgvReports);
            this.Controls.Add(pnlOps);
            this.Controls.Add(pnlHeader);
        }

        private Button CreateBtn(string t, int x, Color c) => new Button { Text = t, Location = new Point(x, 25), Size = new Size(200, 45), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        private void LoadData()
        {
            string sql = "";
            string today = "2026-05-15";

            if (cboReportType.SelectedIndex == 0) 
                sql = $"SELECT e.eventName AS 'Event', DATE_FORMAT(e.eventDate, '%M %d, %Y') AS 'Date', v.venueName AS 'Venue', v.location AS 'City' FROM eventdetails e JOIN venues v ON e.venueID = v.venueID WHERE e.eventDate >= '{today}' ORDER BY e.eventDate ASC";
            else if (cboReportType.SelectedIndex == 1) 
                sql = $"SELECT e.eventName AS 'Event', DATE_FORMAT(e.eventDate, '%M %d, %Y') AS 'Date', v.venueName AS 'Venue', v.location AS 'City' FROM eventdetails e JOIN venues v ON e.venueID = v.venueID WHERE e.eventDate < '{today}' ORDER BY e.eventDate DESC";
            else
                sql = "SELECT v.venueName AS 'Venue Name', v.location AS 'City', COUNT(e.eventID) AS 'Total Events' FROM venues v LEFT JOIN eventdetails e ON v.venueID = e.venueID GROUP BY v.venueID, v.venueName, v.location ORDER BY COUNT(e.eventID) DESC";

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    MySqlDataAdapter adp = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);
                    dgvReports.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show("Database Error: " + ex.Message); }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvReports.Rows.Count == 0) { MessageBox.Show("Please generate data first."); return; }

            Excel.Application xl = new Excel.Application { Visible = true };
            Excel.Workbook wb = xl.Workbooks.Add();
            Excel.Worksheet ws = (Excel.Worksheet)wb.Worksheets[1];
            ws.Name = "Event Report";

          
            try
            {
                string downloadFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                string logoPath = Path.Combine(downloadFolder, "eventbookings.png");

                if (File.Exists(logoPath))
                {
                    Excel.Range logoRange = ws.get_Range("A1", "A3");
                    logoRange.Merge();
                    ws.Shapes.AddPicture(logoPath, Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, (float)logoRange.Left + 5, (float)logoRange.Top + 5, 80, 50);
                }
            }
            catch { ws.Cells[1, 1] = "[ LOGO ]"; }

            ws.Cells[1, 2] = "EVENTBOOK SOLUTIONS INC.";
            ws.get_Range("B1", "E1").Font.Bold = true;
            ws.get_Range("B1", "E1").Font.Size = 18;
            ws.Cells[2, 2] = "Event Management & Information System";
            ws.Cells[3, 2] = cboReportType.Text.ToUpper() + " - OFFICIAL ANALYTICS REPORT";

            
            int startRow = 6;
            for (int i = 0; i < dgvReports.Columns.Count; i++)
            {
                var cell = (Excel.Range)ws.Cells[startRow, i + 1];
                cell.Value = dgvReports.Columns[i].HeaderText;
                cell.Font.Bold = true;
                cell.Interior.Color = ColorTranslator.ToOle(ThemeViolet);
                cell.Font.Color = ColorTranslator.ToOle(Color.White);
                cell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            }

         
            for (int r = 0; r < dgvReports.Rows.Count; r++)
            {
                for (int c = 0; c < dgvReports.Columns.Count; c++)
                {
                    var cell = (Excel.Range)ws.Cells[r + startRow + 1, c + 1];
                    cell.Value = dgvReports.Rows[r].Cells[c].Value?.ToString();
                    cell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                }
            }


            int tallyRow = 1;
            if (cboReportType.SelectedIndex == 2)
            { 
                foreach (DataGridViewRow row in dgvReports.Rows)
                {
                    tallyRow++;
                    ws.Cells[tallyRow, 10] = row.Cells[0].Value?.ToString(); // Venue Name
                    ws.Cells[tallyRow, 11] = row.Cells[2].Value;            // Count (Index 2)
                }
            }
            else
            { 
                Dictionary<string, int> cityStats = new Dictionary<string, int>();
                foreach (DataGridViewRow row in dgvReports.Rows)
                {
                    string city = row.Cells[3].Value?.ToString() ?? "Other";
                    if (!cityStats.ContainsKey(city)) cityStats[city] = 0;
                    cityStats[city]++;
                }
                foreach (var s in cityStats)
                {
                    tallyRow++;
                    ws.Cells[tallyRow, 10] = s.Key;
                    ws.Cells[tallyRow, 11] = s.Value;
                }
            }

            Excel.ChartObject chartObj = ((Excel.ChartObjects)ws.ChartObjects()).Add(550, 80, 400, 300);
            Excel.Range chartRange = ws.Range[ws.Cells[1, 10], ws.Cells[tallyRow, 11]];
            chartObj.Chart.SetSourceData(chartRange);

            if (cboReportType.SelectedIndex == 2)
            {
                chartObj.Chart.ChartType = Excel.XlChartType.xlColumnClustered;
                chartObj.Chart.ChartTitle.Text = "Venue Utilization Statistics";
            }
            else
            {
                chartObj.Chart.ChartType = Excel.XlChartType.xlPie;
                chartObj.Chart.ChartTitle.Text = "Events by City Distribution";
                chartObj.Chart.ApplyDataLabels(Excel.XlDataLabelsType.xlDataLabelsShowPercent);
            }

            int lastDataRow = startRow + dgvReports.Rows.Count + 4;
            ws.Cells[lastDataRow, 1] = "Prepared & Verified by:";
            ws.Cells[lastDataRow + 2, 1] = "________________________________";
            ws.Cells[lastDataRow + 3, 1] = "(Authorized Personnel Signature)";
            ws.get_Range("A" + lastDataRow, "A" + lastDataRow).Font.Bold = true;

            ws.Columns["J:K"].Hidden = true;
            ws.Columns.AutoFit();
        }
    }
}