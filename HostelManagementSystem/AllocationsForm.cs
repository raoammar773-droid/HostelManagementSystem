using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HostelManagement
{
    public class AllocationsForm : Form
    {
        ModernCombo cmbStudent, cmbRoom;
        ModernInput inSearch;
        DataGridView grid;
        Label lblCardTitle, lblCount, lblToast, lblEmpty, lblInfo, lblSelected;
        CardPanel card;
        Timer toastTimer = new Timer { Interval = 2500 };
        int selectedAllocId = 0;

        public AllocationsForm()
        {
            // ----- Form settings (design size, FormScaler isay screen ke hisaab se bada karta hai) -----
            const int W = 1340;
            const int H = 760;
            const int HeaderH = 82;

            Text = "Room Allocations";
            Size = new Size(W, H);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = Kit.Bg;
            DoubleBuffered = true;
            KeyPreview = true;
            Kit.RoundForm(this, 26);

            // ----- Header -----
            var header = new GradientPanel { Bounds = new Rectangle(0, 0, W, HeaderH) };
            Controls.Add(header);

            var lblTitle = new Label
            {
                Text = "Allocations",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(28, 10)
            };
            var lblSub = new Label
            {
                Text = "Give rooms to students and manage check-outs",
                Font = new Font("Segoe UI", 10),
                ForeColor = ColorTranslator.FromHtml("#A5B4FC"),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(31, 52)
            };
            lblCount = new Label
            {
                Text = "0 allocations",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#22D3EE"),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(210, 32),
                Location = new Point(W - 310, 25),
                TextAlign = ContentAlignment.MiddleRight
            };
            lblToast = new Label
            {
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Kit.Green,
                AutoSize = false,
                Size = new Size(460, 36),
                Location = new Point((W - 460) / 2, 23),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            var btnClose = Kit.TopButton("✕", W - 44, 10, Kit.Red);
            btnClose.Click += (s, e) => Close();
            var btnMin = Kit.TopButton("—", W - 78, 10, Kit.Cyan);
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
            int topY = HeaderH + 24;
            int bodyH = H - topY - 24;
            int cardW = 370;

            card = new CardPanel { Bounds = new Rectangle(24, topY, cardW, bodyH) };
            Controls.Add(card);

            lblCardTitle = new Label
            {
                Text = "NEW ALLOCATION",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Kit.Indigo,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(22, 20)
            };
            card.Controls.Add(lblCardTitle);

            int innerW = cardW - 48;
            card.Controls.Add(Caption("STUDENT (WITHOUT ROOM)", 24, 66));
            cmbStudent = new ModernCombo { Location = new Point(24, 88), Width = innerW };
            cmbStudent.Box.DropDownWidth = 420;
            card.Controls.Add(cmbStudent);

            card.Controls.Add(Caption("ROOM (WITH FREE BED)", 24, 152));
            cmbRoom = new ModernCombo { Location = new Point(24, 174), Width = innerW };
            cmbRoom.Box.DropDownWidth = 480;
            card.Controls.Add(cmbRoom);

            lblInfo = new Label
            {
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Kit.TextGray,
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(innerW, 42),
                Location = new Point(24, 236)
            };
            card.Controls.Add(lblInfo);

            var btnAllocate = new ColorButton
            {
                Text = "ALLOCATE ROOM",
                C1 = ColorTranslator.FromHtml("#059669"),
                C2 = ColorTranslator.FromHtml("#10B981"),
                Bounds = new Rectangle(24, 290, innerW, 52)
            };
            btnAllocate.Click += (s, e) => Allocate();
            card.Controls.Add(btnAllocate);

            // divider
            card.Controls.Add(new Panel
            {
                BackColor = Kit.Border,
                Bounds = new Rectangle(24, 378, innerW, 1)
            });

            card.Controls.Add(new Label
            {
                Text = "CHECK-OUT",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Kit.Red,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(22, 398)
            });

            lblSelected = new Label
            {
                Text = "Table me ek row select karo.",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Kit.TextGray,
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(innerW, 54),
                Location = new Point(24, 438)
            };
            card.Controls.Add(lblSelected);

            var btnCheckOut = new ColorButton
            {
                Text = "CHECK-OUT",
                C1 = ColorTranslator.FromHtml("#DC2626"),
                C2 = ColorTranslator.FromHtml("#EF4444"),
                Bounds = new Rectangle(24, 512, innerW, 52)
            };
            btnCheckOut.Click += (s, e) => CheckOut();
            card.Controls.Add(btnCheckOut);

            // ----- Search box -----
            int rightX = 24 + cardW + 20;
            int rightW = W - rightX - 24;

            inSearch = new ModernInput(false) { Location = new Point(rightX, topY), Width = rightW };
            Kit.Placeholder(inSearch.Box, "Search by student name, roll no or room no...");
            inSearch.Box.TextChanged += (s, e) => LoadGrid();
            Controls.Add(inSearch);

            // ----- Grid -----
            int gridY = topY + 62;
            int gridH = bodyH - 62;
            grid = new DataGridView { Bounds = new Rectangle(rightX, gridY, rightW, gridH) };
            Kit.StyleGrid(grid);
            grid.CellClick += Grid_CellClick;
            grid.CellFormatting += Grid_CellFormatting;
            Controls.Add(grid);

            lblEmpty = new Label
            {
                Text = "No allocations found",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Kit.TextGray,
                BackColor = Color.White,
                AutoSize = false,
                Size = new Size(340, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point((rightW - 340) / 2, (gridH - 36) / 2),
                Visible = false
            };
            grid.Controls.Add(lblEmpty);

            // ESC = close
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            // ----- Entrance animation -----
            Shown += (s, e) =>
            {
                Kit.Slide(card, -80, 0, 0);
                Kit.Slide(inSearch, 0, 40, 4);
                Kit.Slide(grid, 0, 60, 8);
            };

            LoadCombos();
            LoadGrid();

            // Form ko laptop ki poori screen par bada karta hai (ye line sabse aakhir me rahe)
            FormScaler.Apply(this);
        }

        // ================= Helpers =================
        Label Caption(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Kit.TextGray,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(x, y)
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
            selectedAllocId = 0;
            lblSelected.Text = "Table me ek row select karo.";
            lblSelected.ForeColor = Kit.TextGray;
            grid.ClearSelection();
        }

        // ================= Data =================
        void LoadCombos()
        {
            try
            {
                var st = Db.GetTable(
                    "SELECT StudentID, FullName + ' (' + RollNo + ')' AS Label FROM Students " +
                    "WHERE StudentID NOT IN (SELECT StudentID FROM Allocations WHERE Status='Active') " +
                    "ORDER BY FullName");
                cmbStudent.Box.DisplayMember = "Label";
                cmbStudent.Box.ValueMember = "StudentID";
                cmbStudent.Box.DataSource = st;

                var rm = Db.GetTable(
                    "SELECT r.RoomID, r.RoomNumber + '  |  ' + CAST(r.Capacity AS NVARCHAR(2)) + '-seater  |  ' + " +
                    "CAST(r.Capacity - COUNT(a.AllocationID) AS NVARCHAR(2)) + ' free  |  Rs ' + " +
                    "CAST(CAST(r.MonthlyFee AS INT) AS NVARCHAR(10)) AS Label " +
                    "FROM Rooms r LEFT JOIN Allocations a ON r.RoomID = a.RoomID AND a.Status = 'Active' " +
                    "GROUP BY r.RoomID, r.RoomNumber, r.Capacity, r.MonthlyFee " +
                    "HAVING r.Capacity - COUNT(a.AllocationID) > 0 " +
                    "ORDER BY r.RoomNumber");
                cmbRoom.Box.DisplayMember = "Label";
                cmbRoom.Box.ValueMember = "RoomID";
                cmbRoom.Box.DataSource = rm;

                lblInfo.Text = st.Rows.Count + " students without room   •   " +
                               rm.Rows.Count + " rooms with free beds";
            }
            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
        }

        void LoadGrid()
        {
            try
            {
                var dt = Db.GetTable(
                    "SELECT a.AllocationID, s.FullName, s.RollNo, r.Floor, r.RoomNumber, " +
                    "r.Capacity AS Seater, r.MonthlyFee, " +
                    "CONVERT(VARCHAR(10), a.AllocationDate, 23) AS AllocationDate, a.Status " +
                    "FROM Allocations a " +
                    "INNER JOIN Students s ON a.StudentID = s.StudentID " +
                    "INNER JOIN Rooms r ON a.RoomID = r.RoomID " +
                    "WHERE s.FullName LIKE @q OR s.RollNo LIKE @q OR r.RoomNumber LIKE @q " +
                    "ORDER BY a.AllocationID DESC",
                    new SqlParameter("@q", "%" + inSearch.Box.Text.Trim() + "%"));

                grid.DataSource = dt;

                if (grid.Columns.Contains("AllocationID")) grid.Columns["AllocationID"].Visible = false;
                SetCol("FullName", "Student", 24);
                SetCol("RollNo", "Roll No", 14);
                SetCol("Floor", "Floor", 9);
                SetCol("RoomNumber", "Room", 11);
                SetCol("Seater", "Seater", 11);
                SetCol("MonthlyFee", "Rent", 14);
                SetCol("AllocationDate", "Date", 17);
                SetCol("Status", "Status", 12);
                if (grid.Columns.Contains("MonthlyFee"))
                    grid.Columns["MonthlyFee"].DefaultCellStyle.Format = "N0";

                grid.ClearSelection();
                lblCount.Text = dt.Rows.Count + (dt.Rows.Count == 1 ? " allocation" : " allocations");
                lblEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
        }

        void SetCol(string name, string header, float weight)
        {
            if (!grid.Columns.Contains(name)) return;
            grid.Columns[name].HeaderText = header;
            grid.Columns[name].FillWeight = weight;
        }

        void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (grid.Columns[e.ColumnIndex].Name != "Status") return;

            e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            e.CellStyle.ForeColor = e.Value.ToString() == "Active"
                ? ColorTranslator.FromHtml("#059669")
                : Kit.TextGray;
        }

        void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = grid.Rows[e.RowIndex];
            selectedAllocId = Convert.ToInt32(r.Cells["AllocationID"].Value);
            lblSelected.Text = "Selected: " + r.Cells["FullName"].Value +
                               "  |  Room " + r.Cells["RoomNumber"].Value +
                               "  |  " + r.Cells["Status"].Value;
            lblSelected.ForeColor = Kit.Indigo;
        }

        // ================= Actions =================
        void Allocate()
        {
            if (cmbStudent.Box.SelectedValue == null)
            {
                Toast("No student without a room available", false);
                return;
            }
            if (cmbRoom.Box.SelectedValue == null)
            {
                Toast("No room with a free bed available", false);
                return;
            }
            int sid = Convert.ToInt32(cmbStudent.Box.SelectedValue);
            int rid = Convert.ToInt32(cmbRoom.Box.SelectedValue);

            try
            {
                int already = Convert.ToInt32(Db.Scalar(
                    "SELECT COUNT(*) FROM Allocations WHERE StudentID=@s AND Status='Active'",
                    new SqlParameter("@s", sid)));
                if (already > 0) { Toast("This student already has a room", false); return; }

                int capacity = Convert.ToInt32(Db.Scalar("SELECT Capacity FROM Rooms WHERE RoomID=@r",
                    new SqlParameter("@r", rid)));
                int occupied = Convert.ToInt32(Db.Scalar(
                    "SELECT COUNT(*) FROM Allocations WHERE RoomID=@r AND Status='Active'",
                    new SqlParameter("@r", rid)));
                if (occupied >= capacity) { Toast("This room is full", false); return; }

                Db.Execute("INSERT INTO Allocations (StudentID, RoomID) VALUES (@s,@r)",
                    new SqlParameter("@s", sid), new SqlParameter("@r", rid));

                string month = DateTime.Now.ToString("yyyy-MM");
                Db.Execute(
                    "IF NOT EXISTS (SELECT 1 FROM Fees WHERE StudentID=@s AND FeeMonth=@m) " +
                    "INSERT INTO Fees (StudentID, FeeMonth, Amount) " +
                    "SELECT @s, @m, MonthlyFee FROM Rooms WHERE RoomID=@r",
                    new SqlParameter("@s", sid), new SqlParameter("@m", month), new SqlParameter("@r", rid));

                LoadCombos(); LoadGrid(); ClearSelected();
                Toast("Room allocated. Fee for " + month + " created (Unpaid)", true);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void CheckOut()
        {
            if (selectedAllocId == 0)
            {
                Toast("Select an allocation from the table first", false);
                return;
            }

            var row = grid.CurrentRow;
            if (row != null && row.Cells["Status"].Value.ToString() == "Left")
            {
                Toast("This student has already checked out", false);
                return;
            }

            if (MessageBox.Show("Check-out this student from the room?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Db.Execute("UPDATE Allocations SET Status='Left' WHERE AllocationID=@id",
                    new SqlParameter("@id", selectedAllocId));
                LoadCombos(); LoadGrid(); ClearSelected();
                Toast("Student checked out successfully", true);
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