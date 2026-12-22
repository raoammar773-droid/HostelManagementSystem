using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HostelManagement
{
    public class LoginForm : Form
    {
        // ---------- Colors ----------
        static readonly Color Indigo = ColorTranslator.FromHtml("#4F46E5");
        static readonly Color TextDark = ColorTranslator.FromHtml("#1E293B");
        static readonly Color TextGray = ColorTranslator.FromHtml("#64748B");
        static readonly Color Red = ColorTranslator.FromHtml("#EF4444");

        ModernInput inUser, inPass;
        AnimButton btnLogin;
        Label lblError;
        CheckBox chkShow;
        Panel right, holder;
        SidePanel side;
        Label lblClose, lblMin;

        Timer anim = new Timer { Interval = 15 };
        List<Control> slideItems = new List<Control>();
        List<int> slideTargets = new List<int>();
        int tick = 0;

        Timer shake = new Timer { Interval = 25 };
        int[] shakeSteps = { -12, 12, -10, 10, -6, 6, -3, 3, 0 };
        int shakeIndex = 0, shakeOriginX;

        public LoginForm()
        {
            // ----- Form settings (full screen) -----
            Text = "Hostel Management - Login";
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            DoubleBuffered = true;
            KeyPreview = true;
            Opacity = 0;

            // ----- Right white panel (fills remaining space) -----
            right = new Panel { BackColor = Color.White, Dock = DockStyle.Fill };
            Controls.Add(right);

            // ----- Left animated panel (45% of screen) -----
            side = new SidePanel { Dock = DockStyle.Left };
            Controls.Add(side);

            // ----- Holder: fixed size login area, always centered -----
            holder = new Panel { BackColor = Color.White, Size = new Size(420, 480) };
            right.Controls.Add(holder);

            // ----- Close & Minimize -----
            lblClose = MakeTopButton("✕", Red);
            lblClose.Click += (s, e) => Application.Exit();
            lblMin = MakeTopButton("—", Indigo);
            lblMin.Click += (s, e) => WindowState = FormWindowState.Minimized;
            right.Controls.Add(lblClose);
            right.Controls.Add(lblMin);

            // ----- Texts -----
            var lblTitle = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true
            };
            var lblSub = new Label
            {
                Text = "Login to your admin account",
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = TextGray,
                AutoSize = true
            };
            var lblUserCap = MakeCaption("USERNAME");
            var lblPassCap = MakeCaption("PASSWORD");

            inUser = new ModernInput(false) { Width = 320 };
            inPass = new ModernInput(true) { Width = 320 };

            chkShow = new CheckBox
            {
                Text = "Show password",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = TextGray,
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            chkShow.CheckedChanged += (s, e) => inPass.Box.UseSystemPasswordChar = !chkShow.Checked;

            btnLogin = new AnimButton { Text = "LOGIN", Size = new Size(320, 46) };
            btnLogin.Click += (s, e) => DoLogin();

            lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Red,
                AutoSize = false,
                Size = new Size(320, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // ----- Add with slide animation (item, X, Y) -----
            AddSlide(holder, lblTitle, 50, 50);
            AddSlide(holder, lblSub, 50, 98);
            AddSlide(holder, lblUserCap, 50, 145);
            AddSlide(holder, inUser, 50, 167);
            AddSlide(holder, lblPassCap, 50, 227);
            AddSlide(holder, inPass, 50, 249);
            AddSlide(holder, chkShow, 50, 305);
            AddSlide(holder, btnLogin, 50, 340);
            AddSlide(holder, lblError, 50, 397);

            // ----- Keep layout correct when size changes -----
            Resize += (s, e) => DoLayout();
            right.Resize += (s, e) => DoLayout();

            // ----- Enter key = Login -----
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; DoLogin(); }
            };

            // ----- Start animations -----
            anim.Tick += AnimTick;
            Shown += (s, e) =>
            {
                DoLayout();
                anim.Start();
                inUser.Box.Focus();
            };

            shake.Tick += ShakeTick;
        }

        // ================= Layout =================
        void DoLayout()
        {
            if (side == null || right == null) return;
            side.Width = (int)(ClientSize.Width * 0.45);
            holder.Left = (right.Width - holder.Width) / 2;
            holder.Top = Math.Max(0, (right.Height - holder.Height) / 2);
            lblClose.Left = right.Width - 45;
            lblMin.Left = right.Width - 75;
        }

        // ================= Helpers =================
        Label MakeCaption(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = TextGray,
                AutoSize = true
            };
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

        void AddSlide(Control parent, Control c, int targetX, int y)
        {
            c.Top = y;
            c.Left = targetX + 100;          // start from right side
            parent.Controls.Add(c);
            slideItems.Add(c);
            slideTargets.Add(targetX);
        }

        // ================= Animations =================
        void AnimTick(object sender, EventArgs e)
        {
            tick++;
            if (Opacity < 1) Opacity = Math.Min(1, Opacity + 0.06);
            bool done = Opacity >= 1;

            for (int i = 0; i < slideItems.Count; i++)
            {
                if (tick < i * 3) { done = false; continue; }   // stagger delay
                int diff = slideTargets[i] - slideItems[i].Left;
                if (diff != 0)
                {
                    int step = diff / 6;
                    if (step == 0) step = Math.Sign(diff);
                    slideItems[i].Left += step;
                    done = false;
                }
            }
            if (done) anim.Stop();
        }

        void StartShake()
        {
            shakeIndex = 0;
            shakeOriginX = holder.Left;
            shake.Start();
        }

        void ShakeTick(object sender, EventArgs e)
        {
            holder.Left = shakeOriginX + shakeSteps[shakeIndex];
            shakeIndex++;
            if (shakeIndex >= shakeSteps.Length)
            {
                shake.Stop();
                holder.Left = shakeOriginX;
            }
        }

        // ================= Login Logic =================
        void DoLogin()
        {
            lblError.Text = "";
            if (inUser.Box.Text.Trim() == "" || inPass.Box.Text == "")
            {
                lblError.Text = "Please enter username and password";
                StartShake();
                return;
            }

            try
            {
                var dt = Db.GetTable(
                    "SELECT * FROM Admins WHERE Username=@u AND Password=@p",
                    new SqlParameter("@u", inUser.Box.Text.Trim()),
                    new SqlParameter("@p", inPass.Box.Text));

                if (dt.Rows.Count == 1)
                {
                    var d = new DashboardForm();
                    d.FormClosed += (s, e) => Close();
                    Hide();
                    d.Show();
                }
                else
                {
                    lblError.Text = "Wrong username or password";
                    StartShake();
                    inPass.Box.SelectAll();
                    inPass.Box.Focus();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Database error!";
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { anim.Dispose(); shake.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // =====================================================
    //  Left side panel: gradient + floating bubbles
    //  (content stays centered and scales with screen size)
    // =====================================================
    public class SidePanel : Panel
    {
        Timer tm = new Timer { Interval = 30 };
        float[] x, y, r, sp;
        Random rnd = new Random();
        bool ready = false;

        public SidePanel()
        {
            DoubleBuffered = true;
            int n = 14;
            x = new float[n]; y = new float[n]; r = new float[n]; sp = new float[n];
            for (int i = 0; i < n; i++)
            {
                r[i] = rnd.Next(25, 110);
                sp[i] = (float)(rnd.NextDouble() * 0.8 + 0.3);
            }
            tm.Tick += (s, e) =>
            {
                if (!ready) return;
                for (int i = 0; i < x.Length; i++)
                {
                    y[i] -= sp[i];
                    if (y[i] + r[i] < 0) { y[i] = Height + r[i]; x[i] = rnd.Next(0, Math.Max(1, Width)); }
                }
                Invalidate();
            };
            tm.Start();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (Width > 50 && Height > 50 && !ready)
            {
                for (int i = 0; i < x.Length; i++)
                {
                    x[i] = rnd.Next(0, Width);
                    y[i] = rnd.Next(0, Height);
                }
                ready = true;
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            if (Width < 10 || Height < 10) return;

            using (var br = new LinearGradientBrush(ClientRectangle,
                ColorTranslator.FromHtml("#0F172A"), ColorTranslator.FromHtml("#4338CA"), 60f))
                g.FillRectangle(br, ClientRectangle);

            // floating bubbles
            if (ready)
                for (int i = 0; i < x.Length; i++)
                    using (var b = new SolidBrush(Color.FromArgb(i % 2 == 0 ? 22 : 14, 6, 182, 212)))
                        g.FillEllipse(b, x[i] - r[i], y[i] - r[i], r[i] * 2, r[i] * 2);

            // content block: centered + scaled
            float k = Math.Min(1.8f, Math.Max(1f, Height / 600f));
            g.TranslateTransform(Width / 2f, Height / 2f);
            g.ScaleTransform(k, k);
            g.TranslateTransform(-170, -230);

            // logo circle
            using (var b = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                g.FillEllipse(b, 40, 60, 70, 70);
            using (var f = new Font("Segoe UI", 28, FontStyle.Bold))
                g.DrawString("H", f, Brushes.White, 59, 69);

            // titles
            using (var f = new Font("Segoe UI", 28, FontStyle.Bold))
                g.DrawString("HOSTEL", f, Brushes.White, 36, 150);
            using (var f = new Font("Segoe UI", 13, FontStyle.Bold))
            using (var b = new SolidBrush(ColorTranslator.FromHtml("#22D3EE")))
                g.DrawString("MANAGEMENT SYSTEM", f, b, 40, 205);

            using (var f = new Font("Segoe UI", 10.5f))
            using (var b = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
            {
                g.DrawString("✔  Student Records", f, b, 42, 290);
                g.DrawString("✔  Room Allocation", f, b, 42, 320);
                g.DrawString("✔  Fee Management", f, b, 42, 350);
                g.DrawString("✔  Reports & Analytics", f, b, 42, 380);
            }
            g.ResetTransform();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tm.Dispose();
            base.Dispose(disposing);
        }
    }

    // =====================================================
    //  Modern rounded input box (border animates on focus)
    // =====================================================
    public class ModernInput : Panel
    {
        public TextBox Box = new TextBox();
        bool focused = false;

        public ModernInput(bool password)
        {
            Height = 46;
            DoubleBuffered = true;
            BackColor = Color.White;

            Box.BorderStyle = BorderStyle.None;
            Box.Font = new Font("Segoe UI", 12);
            Box.BackColor = ColorTranslator.FromHtml("#F1F5F9");
            Box.ForeColor = ColorTranslator.FromHtml("#1E293B");
            Box.UseSystemPasswordChar = password;
            Box.Left = 14;
            Box.Top = 11;
            Box.GotFocus += (s, e) => { focused = true; Invalidate(); };
            Box.LostFocus += (s, e) => { focused = false; Invalidate(); };
            Controls.Add(Box);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Box.Width = Width - 28;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using (var path = RoundRect(rect, 10))
            using (var fill = new SolidBrush(ColorTranslator.FromHtml("#F1F5F9")))
            using (var pen = new Pen(focused ? ColorTranslator.FromHtml("#4F46E5")
                                             : ColorTranslator.FromHtml("#CBD5E1"), focused ? 2f : 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
        }

        public static GraphicsPath RoundRect(Rectangle r, int radius)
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
    }

    // =====================================================
    //  Animated gradient button (smooth hover effect)
    // =====================================================
    public class AnimButton : Control
    {
        float t = 0;                 // 0 = normal, 1 = hover
        bool hover = false, pressed = false;
        Timer tm = new Timer { Interval = 15 };

        public AnimButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 11, FontStyle.Bold);
            ForeColor = Color.White;
            BackColor = Color.White;

            tm.Tick += (s, e) =>
            {
                t += hover ? 0.1f : -0.1f;
                if (t >= 1) { t = 1; tm.Stop(); }
                if (t <= 0) { t = 0; tm.Stop(); }
                Invalidate();
            };
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; tm.Start(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; tm.Start(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }

        static Color Lerp(Color a, Color b, float k)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * k),
                (int)(a.G + (b.G - a.G) * k),
                (int)(a.B + (b.B - a.B) * k));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent != null ? Parent.BackColor : Color.White);

            Color c1 = Lerp(ColorTranslator.FromHtml("#4F46E5"), ColorTranslator.FromHtml("#06B6D4"), t);
            Color c2 = Lerp(ColorTranslator.FromHtml("#06B6D4"), ColorTranslator.FromHtml("#4F46E5"), t);

            int off = pressed ? 2 : 0;
            var rect = new Rectangle(0, off, Width - 1, Height - 3);
            using (var path = ModernInput.RoundRect(rect, 12))
            using (var br = new LinearGradientBrush(rect, c1, c2, 0f))
                g.FillPath(br, path);

            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(Text, Font, Brushes.White, new RectangleF(0, off, Width, Height - 3), sf);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tm.Dispose();
            base.Dispose(disposing);
        }
    }
}