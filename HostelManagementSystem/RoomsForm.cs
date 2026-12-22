using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HostelManagement
{
    public class RoomsForm : Form
    {
        ModernCombo cmbFloor, cmbSeater, cmbFilter;
        ModernInput inNumber, inFee, inSearch;
        DataGridView grid;
        Label lblCardTitle, lblCount, lblToast, lblEmpty;
        CardPanel card;
        Timer toastTimer = new Timer { Interval = 2500 };
        int selectedId = 0;

        public RoomsForm()
        {
            // ----- Form settings -----
            Text = "Rooms";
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
                Text = "Rooms",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(26, 6)
            };
            var lblSub = new Label
            {
                Text = "Manage floors, seaters and monthly rent",
                Font = new Font("Segoe UI", 9),
                ForeColor = ColorTranslator.FromHtml("#A5B4FC"),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(29, 44)
            };
            lblCount = new Label
            {
                Text = "0 rooms",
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
                Size = new Size(380, 32),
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
            card = new CardPanel { Bounds = new Rectangle(24, 94, 300, 482) };
            Controls.Add(card);

            lblCardTitle = new Label
            {
                Text = "NEW ROOM",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Kit.Indigo,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 16)
            };
            card.Controls.Add(lblCardTitle);

            card.Controls.Add(Caption("FLOOR", 22, 54));
            cmbFloor = new ModernCombo { Location = new Point(22, 74), Width = 256 };
            cmbFloor.Box.Items.AddRange(new object[] { "A", "B", "C", "D", "E" });
            card.Controls.Add(cmbFloor);

            card.Controls.Add(Caption("ROOM NO", 22, 124));
            inNumber = new ModernInput(false) { Location = new Point(22, 144), Width = 256 };
            card.Controls.Add(inNumber);

            card.Controls.Add(Caption("SEATER", 22, 194));
            cmbSeater = new ModernCombo { Location = new Point(22, 214), Width = 256 };
            cmbSeater.Box.Items.AddRange(new object[] { "2", "3" });
            card.Controls.Add(cmbSeater);

            card.Controls.Add(Caption("MONTHLY FEE (Rs)", 22, 264));
            inFee = new ModernInput(false) { Location = new Point(22, 284), Width = 256 };
            card.Controls.Add(inFee);

            // fee: sirf digits
            inFee.Box.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };

            cmbFloor.Box.SelectedIndexChanged += (s, e) => SetRent();
            cmbSeater.Box.SelectedIndexChanged += (s, e) => SetRent();

            var btnAdd = MakeBtn("ADD", 22, 346, "#059669", "#10B981");
            var btnUpdate = MakeBtn("UPDATE", 153, 346, "#4F46E5", "#06B6D4");
            var btnDelete = MakeBtn("DELETE", 22, 398, "#DC2626", "#EF4444");
            var btnClear = MakeBtn("CLEAR", 153, 398, "#475569", "#64748B");
            btnAdd.Click += (s, e) => AddRoom();
            btnUpdate.Click += (s, e) => UpdateRoom();
            btnDelete.Click += (s, e) => DeleteRoom();
            btnClear.Click += (s, e) => ClearFields();
            card.Controls.Add(btnAdd);
            card.Controls.Add(btnUpdate);
            card.Controls.Add(btnDelete);
            card.Controls.Add(btnClear);

            card.Controls.Add(new Label
            {
                Text = "Floor + Seater choose karo, fee auto set hogi.",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Kit.TextGray,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(22, 452)
            });

            // ----- Search + Floor filter -----
            inSearch = new ModernInput(false) { Location = new Point(344, 94), Width = 430 };
            Kit.Placeholder(inSearch.Box, "Search by room no...");
            inSearch.Box.TextChanged += (s, e) => LoadData();
            Controls.Add(inSearch);

            cmbFilter = new ModernCombo { Location = new Point(790, 94), Width = 206 };
            cmbFilter.Box.Items.AddRange(new object[] { "All Floors", "Floor A", "Floor B", "Floor C", "Floor D", "Floor E" });
            cmbFilter.Box.SelectedIndex = 0;
            cmbFilter.Box.SelectedIndexChanged += (s, e) => LoadData();
            Controls.Add(cmbFilter);

            // ----- Grid -----
            grid = new DataGridView { Bounds = new Rectangle(344, 152, 652, 424) };
            Kit.StyleGrid(grid);
            grid.CellClick += Grid_CellClick;
            grid.CellFormatting += Grid_CellFormatting;
            Controls.Add(grid);

            lblEmpty = new Label
            {
                Text = "No rooms found",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Kit.TextGray,
                BackColor = Color.White,
                AutoSize = false,
                Size = new Size(300, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(176, 190),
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
                Kit.Slide(cmbFilter, 0, 40, 5);
                Kit.Slide(grid, 0, 60, 8);
            };

            LoadData();

            // Poori screen par scale karne ke liye aakhri line
            FormScaler.Apply(this);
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
                Bounds = new Rectangle(x, y, 125, 46)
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

        // Rent rule: floors A-C -> 3-seater 22000, 2-seater 27000 | floors D-E -> 21000 / 26000
        void SetRent()
        {
            if (cmbFloor.Box.SelectedItem == null || cmbSeater.Box.SelectedItem == null) return;
            string fl = cmbFloor.Box.SelectedItem.ToString();
            bool lowerRate = (fl == "D" || fl == "E");
            bool three = cmbSeater.Box.SelectedItem.ToString() == "3";
            int fee = lowerRate ? (three ? 21000 : 26000) : (three ? 22000 : 27000);
            inFee.Box.Text = fee.ToString();
        }

        // ================= Data =================
        void LoadData()
        {
            try
            {
                string floorFilter = cmbFilter.Box.SelectedIndex <= 0
                    ? "All"
                    : cmbFilter.Box.SelectedItem.ToString().Replace("Floor ", "");

                // LEFT JOIN + GROUP BY: occupied beds and free beds per room
                var dt = Db.GetTable(
                    "SELECT r.RoomID, r.Floor, r.RoomNumber, r.Capacity AS Seater, r.MonthlyFee, " +
                    "COUNT(a.AllocationID) AS Occupied, r.Capacity - COUNT(a.AllocationID) AS Free " +
                    "FROM Rooms r LEFT JOIN Allocations a ON r.RoomID = a.RoomID AND a.Status = 'Active' " +
                    "WHERE r.RoomNumber LIKE @q AND (@f = 'All' OR r.Floor = @f) " +
                    "GROUP BY r.RoomID, r.Floor, r.RoomNumber, r.Capacity, r.MonthlyFee " +
                    "ORDER BY r.RoomNumber",
                    new SqlParameter("@q", "%" + inSearch.Box.Text.Trim() + "%"),
                    new SqlParameter("@f", floorFilter));

                grid.DataSource = dt;

                if (grid.Columns.Contains("RoomID")) grid.Columns["RoomID"].Visible = false;
                if (grid.Columns.Contains("Floor")) grid.Columns["Floor"].FillWeight = 12;
                if (grid.Columns.Contains("RoomNumber"))
                {
                    grid.Columns["RoomNumber"].HeaderText = "Room No";
                    grid.Columns["RoomNumber"].FillWeight = 18;
                }
                if (grid.Columns.Contains("Seater")) grid.Columns["Seater"].FillWeight = 14;
                if (grid.Columns.Contains("MonthlyFee"))
                {
                    grid.Columns["MonthlyFee"].HeaderText = "Monthly Fee";
                    grid.Columns["MonthlyFee"].DefaultCellStyle.Format = "N0";
                    grid.Columns["MonthlyFee"].FillWeight = 22;
                }
                if (grid.Columns.Contains("Occupied")) grid.Columns["Occupied"].FillWeight = 16;
                if (grid.Columns.Contains("Free")) grid.Columns["Free"].FillWeight = 14;

                grid.ClearSelection();
                lblCount.Text = dt.Rows.Count + (dt.Rows.Count == 1 ? " room" : " rooms");
                lblEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
        }

        // Free beds: 0 = red, baaki = green
        void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (grid.Columns[e.ColumnIndex].Name != "Free") return;

            int free;
            if (!int.TryParse(e.Value.ToString(), out free)) return;
            e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            e.CellStyle.ForeColor = free <= 0 ? Kit.Red : ColorTranslator.FromHtml("#059669");
        }

        void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = grid.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(r.Cells["RoomID"].Value);
            cmbFloor.Box.SelectedItem = r.Cells["Floor"].Value.ToString().Trim();
            inNumber.Box.Text = r.Cells["RoomNumber"].Value.ToString();
            cmbSeater.Box.SelectedItem = r.Cells["Seater"].Value.ToString();
            inFee.Box.Text = Convert.ToDecimal(r.Cells["MonthlyFee"].Value).ToString("0");
            lblCardTitle.Text = "EDIT ROOM";
        }

        bool Valid(out int cap, out decimal fee)
        {
            cap = 0; fee = 0;
            if (cmbFloor.Box.SelectedItem == null)
            {
                Toast("Please choose a floor", false);
                return false;
            }
            if (inNumber.Box.Text.Trim() == "")
            {
                Toast("Room No is required", false);
                inNumber.Box.Focus();
                return false;
            }
            if (cmbSeater.Box.SelectedItem == null)
            {
                Toast("Please choose a seater", false);
                return false;
            }
            if (!decimal.TryParse(inFee.Box.Text, out fee))
            {
                Toast("Enter a numeric monthly fee", false);
                inFee.Box.Focus();
                return false;
            }
            cap = int.Parse(cmbSeater.Box.SelectedItem.ToString());
            return true;
        }

        void AddRoom()
        {
            int cap; decimal fee;
            if (!Valid(out cap, out fee)) return;
            try
            {
                Db.Execute(
                    "INSERT INTO Rooms (Floor, RoomNumber, Capacity, MonthlyFee) VALUES (@fl,@n,@c,@f)",
                    new SqlParameter("@fl", cmbFloor.Box.SelectedItem.ToString()),
                    new SqlParameter("@n", inNumber.Box.Text.Trim()),
                    new SqlParameter("@c", cap),
                    new SqlParameter("@f", fee));
                ClearFields(); LoadData();
                Toast("Room added successfully", true);
            }
            catch (Exception ex) { MessageBox.Show("Error (duplicate room no?): " + ex.Message); }
        }

        void UpdateRoom()
        {
            if (selectedId == 0) { Toast("Select a room from the table first", false); return; }
            int cap; decimal fee;
            if (!Valid(out cap, out fee)) return;
            try
            {
                int occupied = Convert.ToInt32(Db.Scalar(
                    "SELECT COUNT(*) FROM Allocations WHERE RoomID=@r AND Status='Active'",
                    new SqlParameter("@r", selectedId)));
                if (occupied > cap)
                {
                    Toast("Room has " + occupied + " students, seater can't be smaller", false);
                    return;
                }
                Db.Execute(
                    "UPDATE Rooms SET Floor=@fl, RoomNumber=@n, Capacity=@c, MonthlyFee=@f WHERE RoomID=@id",
                    new SqlParameter("@fl", cmbFloor.Box.SelectedItem.ToString()),
                    new SqlParameter("@n", inNumber.Box.Text.Trim()),
                    new SqlParameter("@c", cap),
                    new SqlParameter("@f", fee),
                    new SqlParameter("@id", selectedId));
                ClearFields(); LoadData();
                Toast("Room updated successfully", true);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void DeleteRoom()
        {
            if (selectedId == 0) { Toast("Select a room from the table first", false); return; }
            if (MessageBox.Show("Delete this room?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                Db.Execute("DELETE FROM Rooms WHERE RoomID=@id", new SqlParameter("@id", selectedId));
                ClearFields(); LoadData();
                Toast("Room deleted", true);
            }
            catch (Exception)
            {
                Toast("Room has allocation records, cannot delete", false);
            }
        }

        void ClearFields()
        {
            selectedId = 0;
            cmbFloor.Box.SelectedIndex = -1;
            cmbSeater.Box.SelectedIndex = -1;
            inNumber.Box.Clear();
            inFee.Box.Clear();
            grid.ClearSelection();
            lblCardTitle.Text = "NEW ROOM";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) toastTimer.Dispose();
            base.Dispose(disposing);
        }
    }

    // =====================================================
    //  Modern rounded dropdown (border indigo on focus)
    //  Allocations aur Fees forms me bhi yehi use hoga
    // =====================================================
    public class ModernCombo : Panel
    {
        public ComboBox Box = new ComboBox();
        bool focused = false;

        public ModernCombo()
        {
            Height = 46;
            DoubleBuffered = true;
            BackColor = Color.White;

            Box.DropDownStyle = ComboBoxStyle.DropDownList;
            Box.FlatStyle = FlatStyle.Flat;
            Box.Font = new Font("Segoe UI", 11);
            Box.BackColor = ColorTranslator.FromHtml("#F1F5F9");
            Box.ForeColor = ColorTranslator.FromHtml("#1E293B");
            Box.Left = 10;
            Box.Top = 8;
            Box.GotFocus += (s, e) => { focused = true; Invalidate(); };
            Box.LostFocus += (s, e) => { focused = false; Invalidate(); };
            Box.DropDown += (s, e) => { focused = true; Invalidate(); };
            Box.DropDownClosed += (s, e) => { focused = Box.Focused; Invalidate(); };
            Controls.Add(Box);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Box.Width = Width - 20;
            Box.Top = Math.Max(0, (Height - Box.Height) / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Color.White);

            var rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using (var path = Kit.RoundPath(rect, 10))
            using (var fill = new SolidBrush(ColorTranslator.FromHtml("#F1F5F9")))
            using (var pen = new Pen(focused ? Kit.Indigo : ColorTranslator.FromHtml("#CBD5E1"),
                                     focused ? 2f : 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
        }
    }
}