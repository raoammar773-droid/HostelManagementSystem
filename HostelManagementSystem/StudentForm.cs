using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HostelManagement
{
    public class StudentsForm : Form
    {
        ModernInput inName, inRoll, inPhone, inDept, inSearch;
        DataGridView grid;
        Label lblCardTitle, lblCount, lblToast, lblEmpty;
        CardPanel card;
        GradientPanel header;
        Timer toastTimer = new Timer { Interval = 2500 };
        int selectedId = 0;

        public StudentsForm()
        {
            // ----- Form settings (full screen) -----
            Text = "Students";
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Kit.Bg;
            DoubleBuffered = true;
            KeyPreview = true;

            // ----- Layout containers (Fill first, then Top) -----
            var body = new Panel { Dock = DockStyle.Fill, BackColor = Kit.Bg, Padding = new Padding(24) };
            Controls.Add(body);
            header = new GradientPanel { Dock = DockStyle.Top, Height = 70 };
            Controls.Add(header);

            // ----- Header -----
            var lblTitle = new Label
            {
                Text = "Students",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(26, 6)
            };
            var lblSub = new Label
            {
                Text = "Add, edit and search hostel students",
                Font = new Font("Segoe UI", 9),
                ForeColor = ColorTranslator.FromHtml("#A5B4FC"),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(29, 44)
            };
            lblCount = new Label
            {
                Text = "0 students",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#22D3EE"),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(170, 28),
                Top = 21,
                TextAlign = ContentAlignment.MiddleRight
            };
            lblToast = new Label
            {
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Kit.Green,
                AutoSize = false,
                Size = new Size(420, 32),
                Top = 19,
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            var btnClose = Kit.TopButton("✕", 0, 8, Kit.Red);
            btnClose.Click += (s, e) => Close();
            var btnMin = Kit.TopButton("—", 0, 8, Kit.Cyan);
            btnMin.Click += (s, e) => WindowState = FormWindowState.Minimized;

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);
            header.Controls.Add(lblCount);
            header.Controls.Add(lblToast);
            header.Controls.Add(btnClose);
            header.Controls.Add(btnMin);

            header.Resize += (s, e) =>
            {
                btnClose.Left = header.Width - 44;
                btnMin.Left = header.Width - 76;
                lblCount.Left = header.Width - lblCount.Width - 96;
                lblToast.Left = (header.Width - lblToast.Width) / 2;
            };

            toastTimer.Tick += (s, e) => { toastTimer.Stop(); lblToast.Visible = false; };

            // ----- Right area (search + grid) : Fill -----
            var rightArea = new Panel { Dock = DockStyle.Fill, BackColor = Kit.Bg, Padding = new Padding(20, 0, 0, 0) };
            body.Controls.Add(rightArea);

            // ----- Left card : Left -----
            card = new CardPanel { Dock = DockStyle.Left, Width = 340 };
            body.Controls.Add(card);

            lblCardTitle = new Label
            {
                Text = "NEW STUDENT",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Kit.Indigo,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 16)
            };
            card.Controls.Add(lblCardTitle);

            card.Controls.Add(Caption("FULL NAME", 22, 56));
            inName = new ModernInput(false) { Location = new Point(22, 78), Width = 296 };
            card.Controls.Add(inName);

            card.Controls.Add(Caption("ROLL NO", 22, 134));
            inRoll = new ModernInput(false) { Location = new Point(22, 156), Width = 296 };
            card.Controls.Add(inRoll);

            card.Controls.Add(Caption("PHONE", 22, 212));
            inPhone = new ModernInput(false) { Location = new Point(22, 234), Width = 296 };
            card.Controls.Add(inPhone);

            card.Controls.Add(Caption("DEPARTMENT", 22, 290));
            inDept = new ModernInput(false) { Location = new Point(22, 312), Width = 296 };
            card.Controls.Add(inDept);

            // phone: sirf digits, +, -, space
            inPhone.Box.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                    e.KeyChar != '+' && e.KeyChar != '-' && e.KeyChar != ' ')
                    e.Handled = true;
            };

            var btnAdd = MakeBtn("ADD", 22, 384, "#059669", "#10B981");
            var btnUpdate = MakeBtn("UPDATE", 175, 384, "#4F46E5", "#06B6D4");
            var btnDelete = MakeBtn("DELETE", 22, 442, "#DC2626", "#EF4444");
            var btnClear = MakeBtn("CLEAR", 175, 442, "#475569", "#64748B");
            btnAdd.Click += (s, e) => AddStudent();
            btnUpdate.Click += (s, e) => UpdateStudent();
            btnDelete.Click += (s, e) => DeleteStudent();
            btnClear.Click += (s, e) => ClearFields();
            card.Controls.Add(btnAdd);
            card.Controls.Add(btnUpdate);
            card.Controls.Add(btnDelete);
            card.Controls.Add(btnClear);

            card.Controls.Add(new Label
            {
                Text = "Tip: table me row par click karo, edit ho jayegi.",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Kit.TextGray,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(22, 504)
            });

            // ----- Grid (Fill) -----
            grid = new DataGridView { Dock = DockStyle.Fill };
            Kit.StyleGrid(grid);
            grid.CellClick += Grid_CellClick;
            rightArea.Controls.Add(grid);

            // ----- Search (Top) -----
            var searchHolder = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Kit.Bg };
            rightArea.Controls.Add(searchHolder);
            inSearch = new ModernInput(false) { Dock = DockStyle.Top };
            Kit.Placeholder(inSearch.Box, "Search by name or roll no...");
            inSearch.Box.TextChanged += (s, e) => LoadData();
            searchHolder.Controls.Add(inSearch);

            lblEmpty = new Label
            {
                Text = "No students found",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Kit.TextGray,
                BackColor = Color.White,
                AutoSize = false,
                Size = new Size(300, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            grid.Controls.Add(lblEmpty);
            grid.Resize += (s, e) =>
            {
                lblEmpty.Left = (grid.Width - lblEmpty.Width) / 2;
                lblEmpty.Top = 80;
            };

            // ESC = close
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            Shown += (s, e) => inName.Box.Focus();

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
                Bounds = new Rectangle(x, y, 143, 50)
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

        // ================= Data =================
        void LoadData()
        {
            try
            {
                // SEARCH using WHERE + LIKE
                var dt = Db.GetTable(
                    "SELECT StudentID, FullName, RollNo, Phone, Department FROM Students " +
                    "WHERE FullName LIKE @q OR RollNo LIKE @q ORDER BY StudentID DESC",
                    new SqlParameter("@q", "%" + inSearch.Box.Text.Trim() + "%"));

                grid.DataSource = dt;

                if (grid.Columns.Contains("StudentID")) grid.Columns["StudentID"].Visible = false;
                if (grid.Columns.Contains("FullName"))
                {
                    grid.Columns["FullName"].HeaderText = "Full Name";
                    grid.Columns["FullName"].FillWeight = 32;
                }
                if (grid.Columns.Contains("RollNo"))
                {
                    grid.Columns["RollNo"].HeaderText = "Roll No";
                    grid.Columns["RollNo"].FillWeight = 20;
                }
                if (grid.Columns.Contains("Phone")) grid.Columns["Phone"].FillWeight = 24;
                if (grid.Columns.Contains("Department")) grid.Columns["Department"].FillWeight = 24;

                grid.ClearSelection();
                lblCount.Text = dt.Rows.Count + (dt.Rows.Count == 1 ? " student" : " students");
                lblEmpty.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
        }

        void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = grid.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(r.Cells["StudentID"].Value);
            inName.Box.Text = r.Cells["FullName"].Value.ToString();
            inRoll.Box.Text = r.Cells["RollNo"].Value.ToString();
            inPhone.Box.Text = r.Cells["Phone"].Value.ToString();
            inDept.Box.Text = r.Cells["Department"].Value.ToString();
            lblCardTitle.Text = "EDIT STUDENT";
        }

        bool Valid()
        {
            if (inName.Box.Text.Trim() == "")
            {
                Toast("Full name is required", false);
                inName.Box.Focus();
                return false;
            }
            if (inRoll.Box.Text.Trim() == "")
            {
                Toast("Roll No is required", false);
                inRoll.Box.Focus();
                return false;
            }
            return true;
        }

        void AddStudent()
        {
            if (!Valid()) return;
            try
            {
                Db.Execute(
                    "INSERT INTO Students (FullName, RollNo, Phone, Department) VALUES (@n,@r,@p,@d)",
                    new SqlParameter("@n", inName.Box.Text.Trim()),
                    new SqlParameter("@r", inRoll.Box.Text.Trim()),
                    new SqlParameter("@p", inPhone.Box.Text.Trim()),
                    new SqlParameter("@d", inDept.Box.Text.Trim()));
                ClearFields(); LoadData();
                Toast("Student added successfully", true);
            }
            catch (Exception ex) { MessageBox.Show("Error (duplicate roll no?): " + ex.Message); }
        }

        void UpdateStudent()
        {
            if (selectedId == 0) { Toast("Select a student from the table first", false); return; }
            if (!Valid()) return;
            try
            {
                Db.Execute(
                    "UPDATE Students SET FullName=@n, RollNo=@r, Phone=@p, Department=@d WHERE StudentID=@id",
                    new SqlParameter("@n", inName.Box.Text.Trim()),
                    new SqlParameter("@r", inRoll.Box.Text.Trim()),
                    new SqlParameter("@p", inPhone.Box.Text.Trim()),
                    new SqlParameter("@d", inDept.Box.Text.Trim()),
                    new SqlParameter("@id", selectedId));
                ClearFields(); LoadData();
                Toast("Student updated successfully", true);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void DeleteStudent()
        {
            if (selectedId == 0) { Toast("Select a student from the table first", false); return; }
            if (MessageBox.Show("Delete this student (their allocations and fees will also be deleted)?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                Db.Execute("DELETE FROM Students WHERE StudentID=@id", new SqlParameter("@id", selectedId));
                ClearFields(); LoadData();
                Toast("Student deleted", true);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void ClearFields()
        {
            selectedId = 0;
            inName.Box.Clear(); inRoll.Box.Clear(); inPhone.Box.Clear(); inDept.Box.Clear();
            grid.ClearSelection();
            lblCardTitle.Text = "NEW STUDENT";
            inName.Box.Focus();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) toastTimer.Dispose();
            base.Dispose(disposing);
        }
    }
}