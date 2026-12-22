using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HostelManagement
{
    public class MessForm : Form
    {
        static readonly string[] Days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
        public static readonly string[] Meals = { "Breakfast", "Lunch", "Dinner" };
        public static readonly string[] Times = { "7:00 AM - 9:00 AM", "1:00 PM - 3:00 PM", "7:00 PM - 9:00 PM" };
        static readonly int[] StartHour = { 7, 13, 19 };
        static readonly int[] EndHour = { 9, 15, 21 };

        MessGrid grid;
        ModernInput inMenu;
        Label lblSel, lblTime, lblNow, lblToast;
        CardPanel card;
        Panel body;
        GradientPanel header;
        Timer toastTimer = new Timer { Interval = 2500 };
        Timer clock = new Timer { Interval = 1000 };

        public MessForm()
        {
            // ----- Form settings (full screen) -----
            Text = "Mess Schedule";
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Kit.Bg;
            DoubleBuffered = true;
            KeyPreview = true;
            Opacity = 0;

            body = new Panel { Dock = DockStyle.Fill, BackColor = Kit.Bg, Padding = new Padding(24) };
            Controls.Add(body);
            header = new GradientPanel { Dock = DockStyle.Top, Height = 70 };
            Controls.Add(header);

            // ----- Header -----
            var lblTitle = new Label
            {
                Text = "Mess Schedule",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(26, 6)
            };
            var lblSub = new Label
            {
                Text = "Weekly meal menu for the hostel mess",
                Font = new Font("Segoe UI", 9),
                ForeColor = ColorTranslator.FromHtml("#A5B4FC"),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(29, 44)
            };
            lblNow = new Label
            {
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#22D3EE"),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(320, 28),
                TextAlign = ContentAlignment.MiddleRight,
                Top = 21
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
            header.Controls.Add(lblNow);
            header.Controls.Add(lblToast);
            header.Controls.Add(btnClose);
            header.Controls.Add(btnMin);

            header.Resize += (s, e) =>
            {
                btnClose.Left = header.Width - 44;
                btnMin.Left = header.Width - 76;
                lblNow.Left = header.Width - lblNow.Width - 96;
                lblToast.Left = (header.Width - lblToast.Width) / 2;
            };

            toastTimer.Tick += (s, e) => { toastTimer.Stop(); lblToast.Visible = false; };

            // ----- Weekly grid -----
            grid = new MessGrid { Dock = DockStyle.Fill };
            body.Controls.Add(grid);

            // ----- Right edit card -----
            card = new CardPanel { Dock = DockStyle.Right, Width = 340 };
            body.Controls.Add(card);

            card.Controls.Add(new Label
            {
                Text = "EDIT MEAL",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Kit.Indigo,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 16)
            });

            lblSel = new Label
            {
                Text = "Select a meal from the table",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Kit.TextDark,
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(296, 26),
                Location = new Point(22, 52)
            };
            lblTime = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Kit.TextGray,
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(296, 22),
                Location = new Point(22, 80)
            };
            card.Controls.Add(lblSel);
            card.Controls.Add(lblTime);

            card.Controls.Add(Caption("MENU (ONE ITEM PER LINE)", 22, 116));
            inMenu = new ModernInput(false) { Location = new Point(22, 138), Width = 296, Height = 130 };
            inMenu.Box.Multiline = true;
            inMenu.Box.AcceptsReturn = true;
            inMenu.Box.Font = new Font("Segoe UI", 11);
            inMenu.Box.Top = 12;
            inMenu.Box.Height = 106;
            card.Controls.Add(inMenu);

            var btnSave = new ColorButton
            {
                Text = "SAVE MEAL",
                C1 = ColorTranslator.FromHtml("#059669"),
                C2 = ColorTranslator.FromHtml("#10B981"),
                Bounds = new Rectangle(22, 288, 296, 46)
            };
            var btnClear = new ColorButton
            {
                Text = "CLEAR MEAL",
                C1 = ColorTranslator.FromHtml("#DC2626"),
                C2 = ColorTranslator.FromHtml("#EF4444"),
                Bounds = new Rectangle(22, 342, 296, 46)
            };
            btnSave.Click += (s, e) => SaveMeal(false);
            btnClear.Click += (s, e) => SaveMeal(true);
            card.Controls.Add(btnSave);
            card.Controls.Add(btnClear);

            card.Controls.Add(new Panel { BackColor = Kit.Border, Bounds = new Rectangle(22, 408, 296, 1) });

            card.Controls.Add(new Label
            {
                Text = "MESS TIMINGS",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Kit.Indigo,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(20, 420)
            });
            for (int i = 0; i < 3; i++)
            {
                card.Controls.Add(new Label
                {
                    Text = Meals[i],
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Kit.TextDark,
                    BackColor = Color.Transparent,
                    AutoSize = false,
                    Size = new Size(100, 22),
                    Location = new Point(22, 454 + i * 28)
                });
                card.Controls.Add(new Label
                {
                    Text = Times[i],
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Kit.TextGray,
                    BackColor = Color.Transparent,
                    AutoSize = false,
                    Size = new Size(180, 22),
                    Location = new Point(130, 454 + i * 28)
                });
            }

            grid.CellSelected += (r, c) => ShowSelected();

            // ESC = close
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            clock.Tick += (s, e) => UpdateNow();
            clock.Start();

            Shown += (s, e) =>
            {
                grid.StartAnim();
                // select today's current / next meal by default
                int today = ((int)DateTime.Now.DayOfWeek + 6) % 7;
                int col = CurrentMeal();
                if (col < 0) col = 0;
                grid.SelectCell(today, col);
                ShowSelected();
            };

            try
            {
                EnsureTable();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
            UpdateNow();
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

        void Toast(string msg, bool ok)
        {
            lblToast.Text = msg;
            lblToast.BackColor = ok ? Kit.Green : Kit.Red;
            lblToast.Visible = true;
            toastTimer.Stop();
            toastTimer.Start();
        }

        int CurrentMeal()
        {
            var now = DateTime.Now;
            double h = now.Hour + now.Minute / 60.0;
            for (int i = 0; i < 3; i++)
                if (h >= StartHour[i] && h < EndHour[i]) return i;
            return -1;
        }

        void UpdateNow()
        {
            var now = DateTime.Now;
            double h = now.Hour + now.Minute / 60.0;
            int today = ((int)now.DayOfWeek + 6) % 7;
            int cur = CurrentMeal();
            grid.SetNow(today, cur);

            if (cur >= 0)
            {
                lblNow.Text = "Now serving: " + Meals[cur];
                return;
            }
            for (int i = 0; i < 3; i++)
            {
                if (StartHour[i] > h)
                {
                    lblNow.Text = "Next: " + Meals[i] + " at " + Times[i].Substring(0, Times[i].IndexOf(" - "));
                    return;
                }
            }
            lblNow.Text = "Next: Breakfast tomorrow at 7:00 AM";
        }

        // ================= Data =================
        void EnsureTable()
        {
            Db.Execute(
                "IF OBJECT_ID('MessSchedule','U') IS NULL " +
                "CREATE TABLE MessSchedule (" +
                "ScheduleID INT IDENTITY(1,1) PRIMARY KEY, " +
                "DayName NVARCHAR(10) NOT NULL, " +
                "MealType NVARCHAR(10) NOT NULL, " +
                "MenuText NVARCHAR(300) NOT NULL DEFAULT '', " +
                "CONSTRAINT UQ_MessSchedule UNIQUE (DayName, MealType))");

            int n = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM MessSchedule"));
            if (n == 0) Seed();
        }

        void Seed()
        {
            string[,] menu = new string[7, 3]
            {
                { "Paratha\r\nOmelette\r\nChai", "Chicken Karahi\r\nRoti\r\nSalad", "Daal Mash\r\nRoti\r\nRaita" },
                { "Halwa Puri\r\nChana\r\nChai", "Aloo Gosht\r\nRoti\r\nRaita", "Chicken Biryani\r\nRaita\r\nSalad" },
                { "Paratha\r\nFried Egg\r\nChai", "Daal Chawal\r\nSalad\r\nPickle", "Mix Sabzi\r\nRoti\r\nCustard" },
                { "Bread Jam\r\nBoiled Egg\r\nChai", "Chicken Pulao\r\nRaita\r\nSalad", "Keema\r\nRoti\r\nSalad" },
                { "Paratha\r\nAloo Bhujia\r\nChai", "Chicken Biryani\r\nRaita\r\nSalad", "Daal Chana\r\nRoti\r\nKheer" },
                { "Puri Chana\r\nHalwa\r\nChai", "Chicken Qorma\r\nNaan\r\nSalad", "Aloo Palak\r\nRoti\r\nRaita" },
                { "Anda Paratha\r\nLassi\r\nChai", "Mutton Karahi\r\nNaan\r\nSalad", "Chicken Handi\r\nRoti\r\nIce Cream" }
            };
            for (int d = 0; d < 7; d++)
                for (int m = 0; m < 3; m++)
                    Db.Execute("INSERT INTO MessSchedule (DayName, MealType, MenuText) VALUES (@d,@m,@t)",
                        new SqlParameter("@d", Days[d]),
                        new SqlParameter("@m", Meals[m]),
                        new SqlParameter("@t", menu[d, m]));
        }

        void LoadData()
        {
            var dt = Db.GetTable("SELECT DayName, MealType, MenuText FROM MessSchedule");
            var data = new string[7, 3];
            foreach (DataRow r in dt.Rows)
            {
                int d = Array.IndexOf(Days, r["DayName"].ToString().Trim());
                int m = Array.IndexOf(Meals, r["MealType"].ToString().Trim());
                if (d >= 0 && m >= 0) data[d, m] = r["MenuText"].ToString();
            }
            grid.SetData(data);
        }

        void ShowSelected()
        {
            if (grid.SelRow < 0)
            {
                lblSel.Text = "Select a meal from the table";
                lblTime.Text = "";
                inMenu.Box.Text = "";
                return;
            }
            lblSel.Text = Days[grid.SelRow] + "  •  " + Meals[grid.SelCol];
            lblTime.Text = Times[grid.SelCol];
            string t = grid.GetText(grid.SelRow, grid.SelCol) ?? "";
            inMenu.Box.Text = t.Replace("\r\n", "\n").Replace("\n", "\r\n");
        }

        void SaveMeal(bool clear)
        {
            if (grid.SelRow < 0) { Toast("Select a meal from the table first", false); return; }
            string text = clear ? "" : inMenu.Box.Text.Trim();
            if (!clear && text == "")
            {
                Toast("Write the menu first", false);
                inMenu.Box.Focus();
                return;
            }
            try
            {
                Db.Execute(
                    "IF EXISTS (SELECT 1 FROM MessSchedule WHERE DayName=@d AND MealType=@m) " +
                    "UPDATE MessSchedule SET MenuText=@t WHERE DayName=@d AND MealType=@m " +
                    "ELSE INSERT INTO MessSchedule (DayName, MealType, MenuText) VALUES (@d,@m,@t)",
                    new SqlParameter("@d", Days[grid.SelRow]),
                    new SqlParameter("@m", Meals[grid.SelCol]),
                    new SqlParameter("@t", text));
                LoadData();
                ShowSelected();
                Toast(clear ? "Meal cleared" : "Meal saved successfully", true);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { toastTimer.Dispose(); clock.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // =====================================================
    //  Weekly schedule grid: 7 days x 3 meals (custom painted)
    //  Rows slide in one by one, today's row is highlighted,
    //  the meal being served right now glows.
    // =====================================================
    public class MessGrid : Control
    {
        const int DayW = 160, HeadH = 76, RightGap = 18;

        static readonly Color[] M1 = { ColorTranslator.FromHtml("#F59E0B"), ColorTranslator.FromHtml("#10B981"), ColorTranslator.FromHtml("#6366F1") };
        static readonly Color[] M2 = { ColorTranslator.FromHtml("#D97706"), ColorTranslator.FromHtml("#059669"), ColorTranslator.FromHtml("#4F46E5") };

        string[,] data = new string[7, 3];
        int today = -1, nowCol = -1, hr = -1, hc = -1, anim = 0;
        public int SelRow = -1, SelCol = -1;
        public event Action<int, int> CellSelected;
        Timer tm = new Timer { Interval = 15 };

        public MessGrid()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Kit.Bg;
            tm.Tick += (s, e) =>
            {
                anim++;
                Invalidate();
                if (anim > 80) tm.Stop();
            };
        }

        public void StartAnim() { anim = 0; tm.Start(); }
        public void SetData(string[,] d) { data = d; Invalidate(); }
        public string GetText(int r, int c) { return data[r, c]; }
        public void SelectCell(int r, int c) { SelRow = r; SelCol = c; Invalidate(); }
        public void SetNow(int t, int col)
        {
            if (t == today && col == nowCol) return;
            today = t; nowCol = col; Invalidate();
        }

        // ---------- geometry ----------
        float CellW() { return (Width - DayW - RightGap) / 3f; }
        float CellH() { return Math.Max(60f, (Height - HeadH - 6) / 7f); }

        RectangleF CellRect(int r, int c)
        {
            return new RectangleF(DayW + c * CellW() + 4, HeadH + r * CellH() + 4, CellW() - 8, CellH() - 8);
        }

        RectangleF DayRect(int r)
        {
            return new RectangleF(0, HeadH + r * CellH() + 4, DayW - 8, CellH() - 8);
        }

        float RowP(int r)
        {
            float p = (anim - r * 4) / 16f;
            p = Math.Max(0f, Math.Min(1f, p));
            return 1f - (float)Math.Pow(1f - p, 3);
        }

        static Color A(Color c, float p) { return Color.FromArgb((int)(255 * p), c); }
        static Color A(Color c, int alpha, float p) { return Color.FromArgb((int)(alpha * p), c); }

        static GraphicsPath RP(RectangleF r, int radius)
        {
            return Kit.RoundPath(Rectangle.Round(r), radius);
        }

        // ---------- painting ----------
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.Clear(Kit.Bg);
            if (Width < 400 || Height < 250) return;

            float cw = CellW();
            float hp = Math.Min(1f, anim / 12f);

            // column headers
            using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var b = new SolidBrush(A(Kit.TextGray, hp)))
                g.DrawString("WEEKLY MENU", f, b, 12, HeadH - 40);

            for (int c = 0; c < 3; c++)
            {
                var rect = new RectangleF(DayW + c * cw + 4, 2, cw - 8, HeadH - 12);
                using (var path = RP(rect, 14))
                using (var br = new LinearGradientBrush(rect, A(M1[c], hp), A(M2[c], hp), 0f))
                    g.FillPath(br, path);
                using (var f = new Font("Segoe UI", 14, FontStyle.Bold))
                using (var b = new SolidBrush(A(Color.White, hp)))
                    g.DrawString(MessForm.Meals[c], f, b, rect.X + 18, rect.Y + 8);
                using (var f = new Font("Segoe UI", 9.5f))
                using (var b = new SolidBrush(A(Color.White, 225, hp)))
                    g.DrawString(MessForm.Times[c], f, b, rect.X + 19, rect.Y + 36);
            }

            // rows
            for (int r = 0; r < 7; r++)
            {
                float p = RowP(r);
                if (p <= 0f) continue;
                float dy = (1f - p) * 30f;
                bool isToday = r == today;

                // day cell
                var d = DayRect(r);
                d.Y += dy;
                using (var path = RP(d, 12))
                {
                    Color c1 = isToday ? Kit.Indigo : ColorTranslator.FromHtml("#0F172A");
                    Color c2 = isToday ? Kit.Cyan : ColorTranslator.FromHtml("#1E1B4B");
                    using (var br = new LinearGradientBrush(d, A(c1, p), A(c2, p), 0f))
                        g.FillPath(br, path);
                }
                var sf = new StringFormat { LineAlignment = StringAlignment.Center };
                using (var f = new Font("Segoe UI", 12, FontStyle.Bold))
                using (var b = new SolidBrush(A(Color.White, p)))
                {
                    if (isToday)
                        g.DrawString(Days(r), f, b, d.X + 18, d.Y + 20);
                    else
                        g.DrawString(Days(r), f, b, new RectangleF(d.X + 18, d.Y, d.Width - 18, d.Height), sf);
                }
                if (isToday)
                    using (var f = new Font("Segoe UI", 7.5f, FontStyle.Bold))
                    using (var b = new SolidBrush(A(ColorTranslator.FromHtml("#A5F3FC"), p)))
                        g.DrawString("TODAY", f, b, d.X + 19, d.Y + 7);

                // meal cells
                for (int c = 0; c < 3; c++)
                {
                    var rect = CellRect(r, c);
                    rect.Y += dy;
                    bool isNow = isToday && c == nowCol;
                    bool sel = r == SelRow && c == SelCol;
                    bool hov = r == hr && c == hc;
                    if (hov) rect.Y -= 2;

                    using (var path = RP(rect, 12))
                    {
                        if (isNow)
                        {
                            using (var br = new LinearGradientBrush(rect, A(Kit.Indigo, p), A(Kit.Cyan, p), 0f))
                                g.FillPath(br, path);
                        }
                        else
                        {
                            Color fill = isToday ? ColorTranslator.FromHtml("#EEF2FF") : Color.White;
                            using (var br = new SolidBrush(A(fill, p)))
                                g.FillPath(br, path);
                        }

                        Color bc = sel ? Kit.Indigo : (hov ? ColorTranslator.FromHtml("#A5B4FC") : Kit.Border);
                        using (var pen = new Pen(A(bc, p), sel ? 2.5f : 1f))
                            g.DrawPath(pen, path);
                    }

                    // text
                    string t = data[r, c];
                    bool empty = string.IsNullOrWhiteSpace(t);
                    string show = empty ? "- not set -" : t.Replace("\r\n", "  •  ").Replace("\n", "  •  ");

                    float top = isNow ? 22 : 6;
                    var tr = new RectangleF(rect.X + 16, rect.Y + top, rect.Width - 28, rect.Height - top - 6);
                    var tf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisWord };
                    Color tc = isNow ? Color.White : (empty ? Kit.TextGray : Kit.TextDark);
                    using (var f = new Font("Segoe UI", 10.5f, empty ? FontStyle.Italic : FontStyle.Regular))
                    using (var b = new SolidBrush(A(tc, p)))
                        g.DrawString(show, f, b, tr, tf);

                    if (isNow)
                    {
                        var pill = new RectangleF(rect.X + 14, rect.Y + 7, 100, 17);
                        using (var path = RP(pill, 8))
                        using (var br = new SolidBrush(A(Color.White, 60, p)))
                            g.FillPath(br, path);
                        using (var f = new Font("Segoe UI", 7.5f, FontStyle.Bold))
                        using (var b = new SolidBrush(A(Color.White, p)))
                            g.DrawString("NOW SERVING", f, b, pill.X + 8, pill.Y + 2);
                    }
                }
            }
        }

        static readonly string[] DayNames = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
        static string Days(int i) { return DayNames[i]; }

        // ---------- mouse ----------
        bool Hit(Point pt, out int r, out int c)
        {
            for (r = 0; r < 7; r++)
                for (c = 0; c < 3; c++)
                    if (CellRect(r, c).Contains(pt)) return true;
            r = -1; c = -1;
            return false;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int r, c;
            bool ok = Hit(e.Location, out r, out c);
            if (!ok) { r = -1; c = -1; }
            if (r != hr || c != hc)
            {
                hr = r; hc = c;
                Cursor = ok ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hr = -1; hc = -1;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            int r, c;
            if (Hit(e.Location, out r, out c))
            {
                SelRow = r; SelCol = c;
                Invalidate();
                if (CellSelected != null) CellSelected(r, c);
            }
            base.OnMouseClick(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tm.Dispose();
            base.Dispose(disposing);
        }
    }
}