using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HostelManagement
{
    public class FeesForm : Form
    {
        ModernInput inMonth, inSearch;
        ModernCombo cmbStatus;
        DataGridView grid;
        Label lblCount, lblToast, lblEmpty, lblSelected, lblTotal;
        CardPanel card;
        Timer toastTimer = new Timer { Interval = 2500 };
        int selectedFeeId = 0;
        string selectedStatus = "";

        public FeesForm()
        {
            // ----- Form settings -----
            Text = "Fees";
            Size = new Size(1020, 600);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Kit.Bg;
            DoubleBuffered = true;
            KeyPreview = true;
            Kit.RoundForm(this, 26);

            // ----- Header -----
            var header = new GradientPanel { Bounds = new Rectangle(0, 0, 1020, 70) };
            Controls.Add(header);

            var lblTitle = new Label
            {
                Text = "Fees",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(26, 6)
            };
            var lblSub = new Label
            {
                Text = "Generate monthly fees and track payments",
                Font = new Font("Segoe UI", 9),
                ForeColor = ColorTranslator.FromHtml("#A5B4FC"),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(29, 44)
            };
            lblCount = new Label
            {
                Text = "0 fees",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#22D3EE"),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(150, 28),
                Location = new Point(790, 21),
                TextAlign = ContentAlignment.MiddleRight
            };
            lblToast = new Label
            {
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Kit.Green,
                AutoSize = false,
                Size = new Size(400, 32),
                Location = new Point(300, 19),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            var btnClose = Kit.TopButton("✕", 980, 8, Kit.Red);
            btnClose.Click += (s, e) => Close();
            var btnMin = Kit.TopButton("—", 950, 8, Kit.Cyan);
            btnMin.Click += (s, e) => WindowState = FormWindowState.Minimized;

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);
            header.Controls.Add(lblCount);
            header.Controls.Add(lblToast);
            header.Controls.Add(btnClose);
            header.Controls.Add(btnMin);
            Kit.Drag(header); Kit.Drag(lblTitle); Kit.Drag(lblSub);

            toastTimer.Tick += (s, e) => { toastTimer.Stop(); lblToast.Visible = false; };

            // ----- Left card -----
            card = new CardPanel { Bounds = new Rectangle(24, 94, 320, 482) };
            Controls.Add(card);

            card.Controls.Add(new Label
            {
                Text = "FEE FILTERS",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Kit.Indigo,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 16)
            });

            card.Controls.Add(Caption("MONTH (yyyy-MM)", 22, 54));
            inMonth = new ModernInput(false) { Location = new Point(22, 74), Width = 276 };
            inMonth.Box.Text = DateTime.Now.ToString("yyyy-MM");
            inMonth.Box.MaxLength = 7;
            inMonth.Box.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
                    e.Handled = true;
            };
            card.Controls.Add(inMonth);

            card.Controls.Add(Caption("STATUS", 22, 128));
            cmbStatus = new ModernCombo { Location = new Point(22, 148), Width = 276 };
            cmbStatus.Box.Items.AddRange(new object[] { "All", "Paid", "Unpaid" });
            cmbStatus.Box.SelectedIndex = 0;
            card.Controls.Add(cmbStatus);

            var btnGenerate = new ColorButton
            {
                Text = "GENERATE FEES",
                C1 = ColorTranslator.FromHtml("#4F46E5"),
                C2 = ColorTranslator.FromHtml("#06B6D4"),
                Bounds = new Rectangle(22, 208, 276, 46)
            };
            btnGenerate.Click += (s, e) => GenerateFees();
            card.Controls.Add(btnGenerate);

            card.Controls.Add(new Label
            {
                Text = "Har active room wale student ki is month ki fee ban jati hai.",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Kit.TextGray,
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(276, 30),
                Location = new Point(22, 258)
            });

            // divider
            card.Controls.Add(new Panel
            {
                BackColor = Kit.Border,
                Bounds = new Rectangle(22, 302, 276, 1)
            });

            card.Controls.Add(new Label
            {
                Text = "SELECTED FEE",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Kit.Indigo,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 314)
            });

            lblSelected = new Label
            {
                Text = "Table me ek row select karo.",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Kit.TextGray,
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(276, 40),
                Location = new Point(22, 344)
            };
            card.Controls.Add(lblSelected);

            var btnPaid = MakeBtn("MARK PAID", 22, 390, "#059669", "#10B981");
            var btnUnpaid = MakeBtn("UNPAID", 163, 390, "#D97706", "#F59E0B");
            var btnDelete = new ColorButton
            {
                Text = "DELETE FEE",
                C1 = ColorTranslator.FromHtml("#DC2626"),
                C2 = ColorTranslator.FromHtml("#EF4444"),
                Bounds = new Rectangle(22, 436, 276, 40)
            };
            btnPaid.Click += (s, e) => SetStatus("Paid");
            btnUnpaid.Click += (s, e) => SetStatus("Unpaid");
            btnDelete.Click += (s, e) => DeleteFee();
            card.Controls.Add(btnPaid);
            card.Controls.Add(btnUnpaid);
            card.Controls.Add(btnDelete);

            // ----- Search + Unpaid total badge -----
            inSearch = new ModernInput(false) { Location = new Point(364, 94), Width = 410 };
            Kit.Placeholder(inSearch.Box, "Search by student name or roll no...");
            Controls.Add(inSearch);

            lblTotal = new Label
            {
                Text = "Unpaid: Rs 0",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#B91C1C"),
                BackColor = ColorTranslator.FromHtml("#FEE2E2"),
                AutoSize = false,
                Size = new Size(206, 40),
                Location = new Point(790, 97),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(lblTotal);

            // ----- Grid -----
            grid = new DataGridView { Bounds = new Rectangle(364, 152, 632, 424) };
            Kit.StyleGrid(grid);
            grid.CellClick += Grid_CellClick;
            grid.CellFormatting += Grid_CellFormatting;
            Controls.Add(grid);

            lblEmpty = new Label
            {
                Text = "No fees found",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Kit.TextGray,
                BackColor = Color.White,
                AutoSize = false,
                Size = new Size(300, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(166, 190),
                Visible = false
            };
            grid.Controls.Add(lblEmpty);

            // filters (grid banne ke baad connect hote hain)
            inMonth.Box.TextChanged += (s, e) => LoadData();
            inSearch.Box.TextChanged += (s, e) => LoadData();
            cmbStatus.Box.SelectedIndexChanged += (s, e) => LoadData();

            // ESC = close
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            // ----- Entrance animation -----
            Shown += (s, e) =>
            {
                Kit.Slide(card, -80, 0, 0);
                Kit.Slide(inSearch, 0, 40, 4);
                Kit.Slide(lblTotal, 0, 40, 5);
                Kit.Slide(grid, 0, 60, 8);
            };

            LoadData();
        }

        // ================= Helpers =================
        Label Caption(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Kit.TextGray,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        ColorButton MakeBtn(string text, int x, int y, string c1, string c2)
        {
            return new ColorButton
            {
                Text = text,
                C1 = ColorTranslator.FromHtml(c1),
                C2 = ColorTranslator.FromHtml(c2),
                Bounds = new Rectangle(x, y, 135, 40)
            };
        }

        void Toast(string msg, bool ok)
        {
            lblToast.Text = msg;
            lblToast.BackColor = ok ? Kit.Green : Kit.Red;
            lblToast.Visible = true;
            toastTimer.Stop();
            toastTimer.Start();
        }

        void ClearSelected()
        {
            selectedFeeId = 0;
            selectedStatus = "";
            lblSelected.Text = "Table me ek row select karo.";
            lblSelected.ForeColor = Kit.TextGray;
            grid.ClearSelection();
        }

        // ================= Data =================
        void LoadData()
        {
            try
            {
                string m = "%" + inMonth.Box.Text.Trim() + "%";
                string st = cmbStatus.Box.SelectedItem == null ? "All" : cmbStatus.Box.SelectedItem.ToString();

                // INNER JOIN: Fees + Students
                var dt = Db.GetTable(
                    "SELECT f.FeeID, s.FullName, s.RollNo, f.FeeMonth, f.Amount, f.Status, " +
                    "CONVERT(VARCHAR(10), f.PaidDate, 23) AS PaidDate " +
                    "FROM Fees f INNER JOIN Students s ON f.StudentID = s.StudentID " +
                    "WHERE (s.FullName LIKE @q OR s.RollNo LIKE @q) AND f.FeeMonth LIKE @m " +
                    "AND (@st = 'All' OR f.Status = @st) " +
                    "ORDER BY f.FeeMonth DESC, s.FullName",
                    new SqlParameter("@q", "%" + inSearch.Box.Text.Trim() + "%"),
                    new SqlParameter("@m", m),
                    new SqlParameter("@st", st));

                grid.DataSource = dt;

                if (grid.Columns.Contains("FeeID")) grid.Columns["FeeID"].Visible = false;
                SetCol("FullName", "Student", 26);
                SetCol("RollNo", "Roll No", 15);
                SetCol("FeeMonth", "Month", 14);
                SetCol("Amount", "Amount", 15);
                SetCol("Status", "Status", 14);
                SetCol("PaidDate", "Paid Date", 16);
                if (grid.Columns.Contains("Amount"))
                    grid.Columns["Amount"].DefaultCellStyle.Format = "N0";

                ClearSelected();
                lblCount.Text = dt.Rows.Count + (dt.Rows.Count == 1 ? " fee" : " fees");
                lblEmpty.Visible = dt.Rows.Count == 0;

                decimal total = Convert.ToDecimal(Db.Scalar(
                    "SELECT ISNULL(SUM(Amount),0) FROM Fees WHERE Status='Unpaid' AND FeeMonth LIKE @m",
                    new SqlParameter("@m", m)));
                lblTotal.Text = "Unpaid: Rs " + total.ToString("N0");
            }
            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
        }

        void SetCol(string name, string header, float weight)
        {
            if (!grid.Columns.Contains(name)) return;
            grid.Columns[name].HeaderText = header;
            grid.Columns[name].FillWeight = weight;
        }

        // Status: Paid = green, Unpaid = red
        void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (grid.Columns[e.ColumnIndex].Name != "Status") return;

            e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            e.CellStyle.ForeColor = e.Value.ToString() == "Paid"
                ? ColorTranslator.FromHtml("#059669")
                : Kit.Red;
        }

        void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = grid.Rows[e.RowIndex];
            selectedFeeId = Convert.ToInt32(r.Cells["FeeID"].Value);
            selectedStatus = r.Cells["Status"].Value.ToString();
            lblSelected.Text = r.Cells["FullName"].Value +
                               "  |  " + r.Cells["FeeMonth"].Value +
                               "  |  Rs " + Convert.ToDecimal(r.Cells["Amount"].Value).ToString("N0") +
                               "  |  " + selectedStatus;
            lblSelected.ForeColor = Kit.Indigo;
        }

        // ================= Actions =================
        // Creates an Unpaid fee for every student who currently has a room
        void GenerateFees()
        {
            string month = inMonth.Box.Text.Trim();
            if (!Regex.IsMatch(month, @"^\d{4}-\d{2}$"))
            {
                Toast("Enter the month like 2026-12", false);
                inMonth.Box.Focus();
                return;
            }
            try
            {
                int n = Db.Execute(
                    "INSERT INTO Fees (StudentID, FeeMonth, Amount) " +
                    "SELECT a.StudentID, @m, r.MonthlyFee FROM Allocations a " +
                    "INNER JOIN Rooms r ON a.RoomID = r.RoomID " +
                    "WHERE a.Status = 'Active' AND NOT EXISTS " +
                    "(SELECT 1 FROM Fees f WHERE f.StudentID = a.StudentID AND f.FeeMonth = @m)",
                    new SqlParameter("@m", month));
                LoadData();
                Toast(n + " fee record(s) created for " + month, n > 0);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void SetStatus(string status)
        {
            if (selectedFeeId == 0) { Toast("Select a fee from the table first", false); return; }
            if (selectedStatus == status) { Toast("This fee is already " + status, false); return; }
            try
            {
                if (status == "Paid")
                    Db.Execute("UPDATE Fees SET Status='Paid', PaidDate=GETDATE() WHERE FeeID=@id",
                        new SqlParameter("@id", selectedFeeId));
                else
                    Db.Execute("UPDATE Fees SET Status='Unpaid', PaidDate=NULL WHERE FeeID=@id",
                        new SqlParameter("@id", selectedFeeId));
                LoadData();
                Toast("Fee marked as " + status, true);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void DeleteFee()
        {
            if (selectedFeeId == 0) { Toast("Select a fee from the table first", false); return; }
            if (MessageBox.Show("Delete this fee record?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                Db.Execute("DELETE FROM Fees WHERE FeeID=@id", new SqlParameter("@id", selectedFeeId));
                LoadData();
                Toast("Fee deleted", true);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) toastTimer.Dispose();
            base.Dispose(disposing);
        }
    }
}