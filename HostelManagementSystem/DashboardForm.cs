using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HostelManagement
{
    public class DashboardForm : Form
    {
        // ---------- Colors ----------
        static readonly Color Indigo = ColorTranslator.FromHtml("#4F46E5");
        static readonly Color TextDark = ColorTranslator.FromHtml("#1E293B");
        static readonly Color TextGray = ColorTranslator.FromHtml("#64748B");
        static readonly Color Red = ColorTranslator.FromHtml("#EF4444");

        StatCard[] cards = new StatCard[5];
        OccupancyCard ring;
        SideButton[] menu = new SideButton[6];
        SideButton btnRefresh, btnLogout;
        SideBar side;
        Panel content;
        Label lblTime, lblUpdated, lblClose, lblMin;
        Timer clock = new Timer { Interval = 1000 };

        public DashboardForm()
        {
            // ----- Form settings (full screen) -----
            Text = "Hostel Management - Dashboard";
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ColorTranslator.FromHtml("#F8FAFC");
            DoubleBuffered = true;
            Opacity = 0;

            // ----- Right content area (fills) -----
            content = new Panel { BackColor = ColorTranslator.FromHtml("#F8FAFC"), Dock = DockStyle.Fill };
            Controls.Add(content);

            // ----- Left sidebar -----
            side = new SideBar { Dock = DockStyle.Left, Width = 260 };
            Controls.Add(side);

            string[] names = { "Dashboard", "Students", "Rooms", "Allocations", "Fees", "Mess Schedule" };
            string[] icons = { "⌂", "☺", "▦", "⇄", "₨", "☕" };
            for (int i = 0; i < 6; i++)
            {
                menu[i] = new SideButton { Text = names[i], Icon = icons[i] };
                menu[i].SetBounds(10, 120 + i * 52, 240, 44);
                side.Controls.Add(menu[i]);
            }
            menu[0].Active = true;

            btnRefresh = new SideButton { Text = "Refresh", Icon = "⟳" };
            btnRefresh.SetBounds(10, 500, 240, 44);
            btnLogout = new SideButton { Text = "Logout", Icon = "⏻", AccentColor = Red };
            btnLogout.SetBounds(10, 550, 240, 44);
            side.Controls.Add(btnRefresh);
            side.Controls.Add(btnLogout);

            menu[0].Click += (s, e) => LoadSummary();
            menu[1].Click += (s, e) => OpenWithFade(new StudentsForm());
            menu[2].Click += (s, e) => OpenWithFade(new RoomsForm());
            menu[3].Click += (s, e) => OpenWithFade(new AllocationsForm());
            menu[4].Click += (s, e) => OpenWithFade(new FeesForm());
            menu[5].Click += (s, e) => OpenWithFade(new MessForm());
            btnRefresh.Click += (s, e) => LoadSummary();
            btnLogout.Click += (s, e) => Close();

            // ----- Top buttons -----
            lblClose = MakeTopButton("✕", Red);
            lblClose.Click += (s, e) => Application.Exit();
            lblMin = MakeTopButton("—", Indigo);
            lblMin.Click += (s, e) => WindowState = FormWindowState.Minimized;
            content.Controls.Add(lblClose);
            content.Controls.Add(lblMin);

            // ----- Title / subtitle / clock -----
            var lblTitle = new Label
            {
                Text = "Dashboard Overview",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(28, 18)
            };
            var lblSub = new Label
            {
                Text = "Welcome back, Admin. Here is your hostel summary.",
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = TextGray,
                AutoSize = true,
                Location = new Point(30, 66)
            };
            lblTime = new Label
            {
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Indigo,
                AutoSize = false,
                Size = new Size(340, 22),
                Location = new Point(400, 46),
                TextAlign = ContentAlignment.MiddleRight
            };
            content.Controls.Add(lblTitle);
            content.Controls.Add(lblSub);
            content.Controls.Add(lblTime);

            // ----- Stat cards -----
            string[] titles = { "TOTAL STUDENTS", "TOTAL ROOMS", "BEDS OCCUPIED", "BEDS FREE", "UNPAID FEES" };
            string[] c1 = { "#4F46E5", "#0891B2", "#D97706", "#059669", "#DC2626" };
            string[] c2 = { "#6366F1", "#06B6D4", "#F59E0B", "#10B981", "#EF4444" };

            for (int i = 0; i < 5; i++)
            {
                cards[i] = new StatCard
                {
                    Title = titles[i],
                    C1 = ColorTranslator.FromHtml(c1[i]),
                    C2 = ColorTranslator.FromHtml(c2[i]),
                    Cursor = Cursors.Hand,
                    Size = new Size(223, 150)
                };
                content.Controls.Add(cards[i]);
            }

            ring = new OccupancyCard { Size = new Size(223, 150) };
            content.Controls.Add(ring);

            // click on card = open related form
            cards[0].Click += (s, e) => OpenWithFade(new StudentsForm());
            cards[1].Click += (s, e) => OpenWithFade(new RoomsForm());
            cards[2].Click += (s, e) => OpenWithFade(new AllocationsForm());
            cards[3].Click += (s, e) => OpenWithFade(new AllocationsForm());
            cards[4].Click += (s, e) => OpenWithFade(new FeesForm());

            lblUpdated = new Label
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = TextGray,
                AutoSize = true,
                Location = new Point(30, 450)
            };
            content.Controls.Add(lblUpdated);

            // ----- Layout on resize -----
            content.Resize += (s, e) => DoLayout();
            side.Resize += (s, e) => DoLayout();

            // ----- Clock -----
            clock.Tick += (s, e) => UpdateClock();
            clock.Start();
            UpdateClock();

            // ----- Start animations -----
            Shown += (s, e) =>
            {
                DoLayout();
                PlayFormFadeIn(this);
                for (int i = 0; i < cards.Length; i++) cards[i].StartEnter(i * 5 + 4);
                ring.StartEnter(5 * 5 + 4);
            };

            Activated += (s, e) => { if (Opacity >= 1) LoadSummary(); };

            LoadSummary();
        }

        // ================= Layout =================
        void DoLayout()
        {
            if (content == null || ring == null || btnLogout == null) return;

            int w = content.Width, h = content.Height;
            lblClose.Left = w - 45;
            lblMin.Left = w - 75;
            lblTime.Left = w - lblTime.Width - 30;

            int gap = 24, left = 30, top = 105;
            int cw = (w - left * 2 - gap * 2) / 3;
            int ch = (h - top - 70 - gap) / 2;
            if (cw < 180) cw = 180;
            if (ch < 140) ch = 140;

            for (int i = 0; i < 6; i++)
            {
                AnimCard c = i < 5 ? (AnimCard)cards[i] : ring;
                int col = i % 3, row = i / 3;
                c.Size = new Size(cw, ch);
                c.Left = left + col * (cw + gap);
                c.BaseTop = top + row * (ch + gap);
                c.Top = c.BaseTop;
            }

            lblUpdated.Left = left;
            lblUpdated.Top = Math.Min(h - 36, top + 2 * ch + gap + 18);

            btnRefresh.Top = side.Height - 112;
            btnLogout.Top = side.Height - 62;
        }

        // ================= Helpers =================
        void UpdateClock()
        {
            lblTime.Text = DateTime.Now.ToString("dddd, dd MMM yyyy   •   hh:mm:ss tt");
        }

        Label MakeTopButton(string text, Color hover)
        {
            var l = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = TextGray,
                AutoSize = false,
                Size = new Size(28, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 10),
                Cursor = Cursors.Hand
            };
            l.MouseEnter += (s, e) => l.ForeColor = hover;
            l.MouseLeave += (s, e) => l.ForeColor = TextGray;
            return l;
        }

        void OpenWithFade(Form next)
        {
            next.StartPosition = FormStartPosition.CenterScreen;
            next.Opacity = 0;
            next.Show();
            PlayFormFadeIn(next);
        }

        void PlayFormFadeIn(Form target)
        {
            var t = new Timer { Interval = 15 };
            t.Tick += (s, e) =>
            {
                if (target.IsDisposed) { t.Stop(); t.Dispose(); return; }
                if (target.Opacity + 0.08 >= 1.0)
                {
                    target.Opacity = 1.0;
                    t.Stop(); t.Dispose();
                }
                else target.Opacity += 0.08;
            };
            t.Start();
        }

        // ================= Load data =================
        void LoadSummary()
        {
            try
            {
                int students = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Students"));
                int rooms = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Rooms"));
                int beds = Convert.ToInt32(Db.Scalar("SELECT ISNULL(SUM(Capacity),0) FROM Rooms"));
                int occupied = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Allocations WHERE Status='Active'"));
                var dt = Db.GetTable("SELECT COUNT(*) AS Cnt, ISNULL(SUM(Amount),0) AS Total FROM Fees WHERE Status='Unpaid'");
                int unpaidCount = Convert.ToInt32(dt.Rows[0]["Cnt"]);
                decimal unpaidTotal = Convert.ToDecimal(dt.Rows[0]["Total"]);

                cards[0].SetValue(students, "registered students");
                cards[1].SetValue(rooms, beds + " beds in total");
                cards[2].SetValue(occupied, "active allocations");
                cards[3].SetValue(beds - occupied, "ready to allocate");
                cards[4].SetValue(unpaidCount, "Rs " + unpaidTotal.ToString("N0") + " pending");

                float pct = beds > 0 ? occupied * 100f / beds : 0;
                ring.SetData(pct, occupied, beds);

                lblUpdated.Text = "Last updated: " + DateTime.Now.ToString("hh:mm:ss tt");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) clock.Dispose();
            base.Dispose(disposing);
        }
    }

    // =====================================================
    //  Left sidebar background (gradient + logo)
    // =====================================================
    public class SideBar : Panel
    {
        public static readonly Color Top = ColorTranslator.FromHtml("#0F172A");
        public static readonly Color Bottom = ColorTranslator.FromHtml("#1E1B4B");

        public SideBar() { DoubleBuffered = true; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            if (Width < 10 || Height < 10) return;

            using (var br = new LinearGradientBrush(ClientRectangle, Top, Bottom, 90f))
                g.FillRectangle(br, ClientRectangle);

            // logo
            using (var b = new SolidBrush(Color.FromArgb(50, 6, 182, 212)))
                g.FillEllipse(b, 22, 26, 52, 52);
            using (var f = new Font("Segoe UI", 20, FontStyle.Bold))
                g.DrawString("H", f, Brushes.White, 35, 32);
            using (var f = new Font("Segoe UI", 15, FontStyle.Bold))
                g.DrawString("HOSTEL", f, Brushes.White, 82, 28);
            using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var b = new SolidBrush(ColorTranslator.FromHtml("#22D3EE")))
                g.DrawString("MANAGEMENT", f, b, 84, 54);

            using (var f = new Font("Segoe UI", 8, FontStyle.Bold))
            using (var b = new SolidBrush(ColorTranslator.FromHtml("#64748B")))
                g.DrawString("MAIN MENU", f, b, 22, 96);

            using (var p = new Pen(Color.FromArgb(40, 255, 255, 255)))
                g.DrawLine(p, 20, Height - 126, Width - 20, Height - 126);
        }
    }

    // =====================================================
    //  Sidebar button (smooth hover + indicator bar)
    // =====================================================
    public class SideButton : Control
    {
        public string Icon = "";
        public Color AccentColor = ColorTranslator.FromHtml("#06B6D4");
        bool active;
        public bool Active { get { return active; } set { active = value; Invalidate(); } }

        float t = 0;
        bool hover = false;
        Timer tm = new Timer { Interval = 15 };

        public SideButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            tm.Tick += (s, e) =>
            {
                t += hover ? 0.15f : -0.15f;
                if (t >= 1) { t = 1; tm.Stop(); }
                if (t <= 0) { t = 0; tm.Stop(); }
                Invalidate();
            };
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; tm.Start(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; tm.Start(); base.OnMouseLeave(e); }
        protected override void OnMove(EventArgs e) { base.OnMove(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // background = same color as the sidebar gradient at this position
            float ky = 0;
            if (Parent != null && Parent.Height > 0)
                ky = Math.Max(0f, Math.Min(1f, (Top + Height / 2f) / Parent.Height));
            g.Clear(Lerp(SideBar.Top, SideBar.Bottom, ky));

            float k = active ? 1f : t;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);

            // background highlight
            int alpha = active ? 70 : (int)(45 * t);
            using (var path = Round(rect, 10))
            using (var br = new SolidBrush(Color.FromArgb(alpha, AccentColor)))
                g.FillPath(br, path);

            // left indicator bar (grows on hover)
            int barH = (int)(24 * k);
            using (var br = new SolidBrush(AccentColor))
                g.FillRectangle(br, 0, (Height - barH) / 2, 4, barH);

            // icon + text
            Color txt = Color.FromArgb(
                (int)(148 + (255 - 148) * k),
                (int)(163 + (255 - 163) * k),
                (int)(184 + (255 - 184) * k));
            float shift = 4 * k;
            using (var br = new SolidBrush(txt))
            {
                using (var f = new Font("Segoe UI Symbol", 13))
                    g.DrawString(Icon, f, br, 16 + shift, 9);
                using (var f = new Font("Segoe UI", 10.5f, FontStyle.Bold))
                    g.DrawString(Text, f, br, 50 + shift, 11);
            }
        }

        static Color Lerp(Color a, Color b, float k)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * k),
                (int)(a.G + (b.G - a.G) * k),
                (int)(a.B + (b.B - a.B) * k));
        }

        static GraphicsPath Round(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tm.Dispose();
            base.Dispose(disposing);
        }
    }

    // =====================================================
    //  Base card: slide-up entrance + hover lift
    // =====================================================
    public abstract class AnimCard : Control
    {
        public int BaseTop;
        protected float hoverT = 0, enterT = 1;
        protected bool hover = false;
        int delay = 0;
        Timer tm = new Timer { Interval = 15 };

        protected AnimCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            tm.Tick += (s, e) => DoTick();
        }

        public void StartEnter(int delayTicks)
        {
            delay = delayTicks;
            enterT = 0;
            Visible = false;
            Top = BaseTop + 50;
            tm.Start();
        }

        void DoTick()
        {
            if (delay > 0) { delay--; return; }
            if (!Visible) Visible = true;
            bool changed = false;

            if (enterT < 1) { enterT = Math.Min(1, enterT + 0.07f); changed = true; }

            float target = hover ? 1 : 0;
            if (hoverT != target)
            {
                hoverT += hover ? 0.15f : -0.15f;
                hoverT = Math.Max(0, Math.Min(1, hoverT));
                changed = true;
            }

            if (Step()) changed = true;

            if (changed)
            {
                float eased = 1f - (float)Math.Pow(1f - enterT, 3);
                Top = BaseTop + (int)((1 - eased) * 50) - (int)(6 * hoverT);
                Invalidate();
            }
        }

        protected virtual bool Step() { return false; }

        // text/ring scale (design size is 223 x 150)
        protected float Scale()
        {
            return Math.Max(0.8f, Math.Min(Width / 223f, Height / 150f));
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; base.OnMouseLeave(e); }

        public static GraphicsPath Round(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tm.Dispose();
            base.Dispose(disposing);
        }
    }

    // =====================================================
    //  Colored gradient card with count-up number
    // =====================================================
    public class StatCard : AnimCard
    {
        public string Title = "", Sub = "";
        public Color C1 = Color.Blue, C2 = Color.Cyan;
        int shown = 0, startVal = 0, target = 0, step = 0;
        bool counting = false;

        public void SetValue(int value, string sub)
        {
            Sub = sub;
            startVal = shown;
            target = value;
            step = 0;
            counting = true;
            Invalidate();
        }

        protected override bool Step()
        {
            if (!counting || enterT < 0.6f) return false;
            step++;
            float p = Math.Min(1f, step / 28f);
            float eased = 1f - (float)Math.Pow(1f - p, 3);
            shown = (int)Math.Round(startVal + (target - startVal) * eased);
            if (p >= 1f) counting = false;
            return true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent != null ? Parent.BackColor : Color.White);
            if (Width < 20 || Height < 30) return;

            float k = Scale();
            var rect = new Rectangle(2, 2, Width - 6, Height - 14);

            // shadow (gets stronger on hover)
            int a = (int)(28 + 40 * hoverT);
            using (var sp = Round(new Rectangle(rect.X + 3, rect.Y + 7 + (int)(3 * hoverT), rect.Width - 6, rect.Height), 16))
            using (var sb = new SolidBrush(Color.FromArgb(a, C2)))
                g.FillPath(sb, sp);

            using (var path = Round(rect, 16))
            {
                using (var br = new LinearGradientBrush(rect, C1, C2, 45f))
                    g.FillPath(br, path);

                // decorative circles
                g.SetClip(path);
                using (var b = new SolidBrush(Color.FromArgb(35, 255, 255, 255)))
                    g.FillEllipse(b, rect.Right - 80 * k, rect.Y - 35 * k, 130 * k, 130 * k);
                using (var b = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
                    g.FillEllipse(b, rect.Right - 40 * k, rect.Bottom - 55 * k, 100 * k, 100 * k);
                g.ResetClip();
            }

            // text (scaled with card size)
            g.ScaleTransform(k, k);
            using (var f = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (var b = new SolidBrush(Color.FromArgb(225, 255, 255, 255)))
                g.DrawString(Title, f, b, 20, 18);

            using (var f = new Font("Segoe UI", 32, FontStyle.Bold))
                g.DrawString(shown.ToString(), f, Brushes.White, 17, 42);

            using (var f = new Font("Segoe UI", 9))
            using (var b = new SolidBrush(Color.FromArgb(215, 255, 255, 255)))
                g.DrawString(Sub, f, b, 20, 108);
            g.ResetTransform();
        }
    }

    // =====================================================
    //  White card with animated occupancy ring
    // =====================================================
    public class OccupancyCard : AnimCard
    {
        float shownPct = 0, targetPct = 0;
        int occ = 0, total = 0;

        public void SetData(float pct, int occupied, int totalBeds)
        {
            targetPct = pct;
            occ = occupied;
            total = totalBeds;
            Invalidate();
        }

        protected override bool Step()
        {
            if (enterT < 0.6f) return false;
            float diff = targetPct - shownPct;
            if (Math.Abs(diff) < 0.2f)
            {
                if (shownPct != targetPct) { shownPct = targetPct; return true; }
                return false;
            }
            shownPct += diff * 0.1f;
            return true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent != null ? Parent.BackColor : Color.White);
            if (Width < 20 || Height < 30) return;

            float k = Scale();
            var rect = new Rectangle(2, 2, Width - 6, Height - 14);

            int a = (int)(14 + 30 * hoverT);
            using (var sp = Round(new Rectangle(rect.X + 3, rect.Y + 7 + (int)(3 * hoverT), rect.Width - 6, rect.Height), 16))
            using (var sb = new SolidBrush(Color.FromArgb(a, 79, 70, 229)))
                g.FillPath(sb, sp);

            using (var path = Round(rect, 16))
            using (var fill = new SolidBrush(Color.White))
            using (var pen = new Pen(ColorTranslator.FromHtml("#E2E8F0"), 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            // everything below is scaled with card size
            g.ScaleTransform(k, k);

            using (var f = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (var b = new SolidBrush(ColorTranslator.FromHtml("#64748B")))
                g.DrawString("OCCUPANCY", f, b, 20, 18);

            // ring
            var rr = new Rectangle(26, 48, 80, 80);
            using (var pen = new Pen(ColorTranslator.FromHtml("#E2E8F0"), 11f))
                g.DrawEllipse(pen, rr);

            if (shownPct > 0.5f)
            {
                using (var br = new LinearGradientBrush(rr,
                    ColorTranslator.FromHtml("#4F46E5"), ColorTranslator.FromHtml("#06B6D4"), 45f))
                using (var pen = new Pen(br, 11f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawArc(pen, rr, -90, 360f * Math.Min(100f, shownPct) / 100f);
                }
            }

            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using (var f = new Font("Segoe UI", 13, FontStyle.Bold))
            using (var b = new SolidBrush(ColorTranslator.FromHtml("#1E293B")))
                g.DrawString((int)Math.Round(shownPct) + "%", f, b, new RectangleF(rr.X, rr.Y, rr.Width, rr.Height), sf);

            using (var f = new Font("Segoe UI", 17, FontStyle.Bold))
            using (var b = new SolidBrush(ColorTranslator.FromHtml("#1E293B")))
                g.DrawString(occ + " / " + total, f, b, 120, 66);
            using (var f = new Font("Segoe UI", 9))
            using (var b = new SolidBrush(ColorTranslator.FromHtml("#64748B")))
                g.DrawString("beds in use", f, b, 122, 96);
            g.ResetTransform();
        }
    }
}