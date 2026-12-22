using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace HostelManagement
{
    // =====================================================
    //  Shared helpers: colors, drag, rounded form, grid style
    // =====================================================
    public static class Kit
    {
        public static readonly Color Navy = ColorTranslator.FromHtml("#0F172A");
        public static readonly Color Indigo = ColorTranslator.FromHtml("#4F46E5");
        public static readonly Color Cyan = ColorTranslator.FromHtml("#06B6D4");
        public static readonly Color Green = ColorTranslator.FromHtml("#10B981");
        public static readonly Color Red = ColorTranslator.FromHtml("#EF4444");
        public static readonly Color TextDark = ColorTranslator.FromHtml("#1E293B");
        public static readonly Color TextGray = ColorTranslator.FromHtml("#64748B");
        public static readonly Color Bg = ColorTranslator.FromHtml("#F8FAFC");
        public static readonly Color Border = ColorTranslator.FromHtml("#E2E8F0");

        [DllImport("Gdi32.dll")]
        static extern IntPtr CreateRoundRectRgn(int l, int t, int r, int b, int w, int h);
        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll")] static extern int SendMessage(IntPtr h, int msg, int w, int l);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessage")]
        static extern int SendMessageStr(IntPtr h, int msg, int w, string l);

        public static void RoundForm(Form f, int radius)
        {
            f.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, f.Width, f.Height, radius, radius));
        }

        // Borderless form ko is control se pakar ke drag kar sakte hain
        public static void Drag(Control c)
        {
            c.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                var f = c.FindForm();
                if (f == null) return;
                ReleaseCapture();
                SendMessage(f.Handle, 0xA1, 0x2, 0);
            };
        }

        // TextBox me grey placeholder text
        public static void Placeholder(TextBox tb, string text)
        {
            if (tb.IsHandleCreated) SendMessageStr(tb.Handle, 0x1501, 1, text);
            else tb.HandleCreated += (s, e) => SendMessageStr(tb.Handle, 0x1501, 1, text);
        }

        public static GraphicsPath RoundPath(Rectangle r, int radius)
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

        public static Color Lerp(Color a, Color b, float k)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * k),
                (int)(a.G + (b.G - a.G) * k),
                (int)(a.B + (b.B - a.B) * k));
        }

        // Chhota label-button (X / minimize) header ke liye
        public static Label TopButton(string text, int x, int y, Color hover)
        {
            var l = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#CBD5E1"),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(28, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(x, y),
                Cursor = Cursors.Hand
            };
            l.MouseEnter += (s, e) => l.ForeColor = hover;
            l.MouseLeave += (s, e) => l.ForeColor = ColorTranslator.FromHtml("#CBD5E1");
            return l;
        }

        // Control ko offset se uski asli jagah tak smoothly slide karta hai
        public static void Slide(Control c, int dx, int dy, int delayTicks)
        {
            Point target = c.Location;
            c.Location = new Point(target.X + dx, target.Y + dy);
            int tick = 0;
            var t = new Timer { Interval = 15 };
            t.Tick += (s, e) =>
            {
                if (c.IsDisposed) { t.Stop(); t.Dispose(); return; }
                tick++;
                if (tick < delayTicks) return;
                int ddx = target.X - c.Left, ddy = target.Y - c.Top;
                if (ddx == 0 && ddy == 0) { t.Stop(); t.Dispose(); return; }
                c.Left += StepOf(ddx);
                c.Top += StepOf(ddy);
            };
            t.Start();
        }

        static int StepOf(int d)
        {
            if (d == 0) return 0;
            int s = d / 6;
            return s == 0 ? Math.Sign(d) : s;
        }

        // Modern DataGridView style (header, alternate rows, hover row)
        public static void StyleGrid(DataGridView g)
        {
            typeof(DataGridView).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic).SetValue(g, true, null);

            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.GridColor = Border;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            var hs = g.ColumnHeadersDefaultCellStyle;
            hs.BackColor = Navy;
            hs.ForeColor = Color.White;
            hs.SelectionBackColor = Navy;
            hs.SelectionForeColor = Color.White;
            hs.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            hs.Alignment = DataGridViewContentAlignment.MiddleLeft;
            hs.Padding = new Padding(10, 0, 0, 0);

            g.RowTemplate.Height = 38;
            var ds = g.DefaultCellStyle;
            ds.Font = new Font("Segoe UI", 10);
            ds.BackColor = Color.White;
            ds.ForeColor = TextDark;
            ds.SelectionBackColor = ColorTranslator.FromHtml("#E0E7FF");
            ds.SelectionForeColor = ColorTranslator.FromHtml("#3730A3");
            ds.Padding = new Padding(10, 0, 0, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");

            // hover row
            g.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < g.Rows.Count)
                    g.Rows[e.RowIndex].DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#EEF2FF");
            };
            g.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < g.Rows.Count)
                    g.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Empty;
            };
        }
    }

    // =====================================================
    //  Gradient header panel (with soft bubbles)
    // =====================================================
    public class GradientPanel : Panel
    {
        public Color C1 = ColorTranslator.FromHtml("#0F172A");
        public Color C2 = ColorTranslator.FromHtml("#4338CA");
        public float Angle = 0f;

        public GradientPanel() { DoubleBuffered = true; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var br = new LinearGradientBrush(ClientRectangle, C1, C2, Angle))
                g.FillRectangle(br, ClientRectangle);
            using (var b = new SolidBrush(Color.FromArgb(24, 6, 182, 212)))
                g.FillEllipse(b, Width - 230, -90, 240, 240);
            using (var b = new SolidBrush(Color.FromArgb(16, 255, 255, 255)))
                g.FillEllipse(b, Width - 430, 25, 110, 110);
        }
    }

    // =====================================================
    //  White rounded card with soft shadow
    // =====================================================
    public class CardPanel : Panel
    {
        public CardPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Kit.Bg);

            var rect = new Rectangle(2, 2, Width - 8, Height - 10);
            using (var sp = Kit.RoundPath(new Rectangle(rect.X + 3, rect.Y + 6, rect.Width - 6, rect.Height), 16))
            using (var sb = new SolidBrush(Color.FromArgb(22, 79, 70, 229)))
                g.FillPath(sb, sp);

            using (var path = Kit.RoundPath(rect, 16))
            using (var fill = new SolidBrush(Color.White))
            using (var pen = new Pen(Kit.Border, 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
        }
    }

    // =====================================================
    //  Gradient button with any 2 colors (smooth hover)
    // =====================================================
    public class ColorButton : Control
    {
        public Color C1 = ColorTranslator.FromHtml("#4F46E5");
        public Color C2 = ColorTranslator.FromHtml("#06B6D4");

        float t = 0;
        bool hover = false, pressed = false;
        Timer tm = new Timer { Interval = 15 };

        public ColorButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 10, FontStyle.Bold);
            ForeColor = Color.White;

            tm.Tick += (s, e) =>
            {
                t += hover ? 0.12f : -0.12f;
                if (t >= 1) { t = 1; tm.Stop(); }
                if (t <= 0) { t = 0; tm.Stop(); }
                Invalidate();
            };
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; tm.Start(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; tm.Start(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Parent != null ? Parent.BackColor : Color.White);

            Color a = Kit.Lerp(C1, Color.White, 0.18f * t);
            Color b = Kit.Lerp(C2, Color.White, 0.18f * t);

            int off = pressed ? 2 : 0;
            var rect = new Rectangle(0, off, Width - 1, Height - 7);

            if (!pressed)
            {
                using (var sp = Kit.RoundPath(new Rectangle(3, 5, Width - 7, Height - 7), 11))
                using (var sb = new SolidBrush(Color.FromArgb((int)(40 + 35 * t), C2)))
                    g.FillPath(sb, sp);
            }

            using (var path = Kit.RoundPath(rect, 11))
            using (var br = new LinearGradientBrush(rect, a, b, 0f))
                g.FillPath(br, path);

            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using (var tb = new SolidBrush(ForeColor))
                g.DrawString(Text, Font, tb, new RectangleF(0, off, Width, Height - 7), sf);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tm.Dispose();
            base.Dispose(disposing);
        }
    }
}