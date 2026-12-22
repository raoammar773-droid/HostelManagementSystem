using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HostelManagement
{
    // =====================================================
    //  FormScaler: kisi bhi fixed-size form ko poori screen
    //  par bada kar deta hai (controls + fonts scale hote hain).
    //
    //  Use: form ke constructor ki AAKHRI line me likho:
    //       FormScaler.Apply(this);
    // =====================================================
    public static class FormScaler
    {
        class Item
        {
            public Control C;
            public Rectangle B;
            public Font F;
            public int RowH, HeadH;
            public Font CellF, HeadF;
        }

        public static void Apply(Form f)
        {
            Size design = f.Size;                // form ka asli design size (border hatne se pehle)
            var items = new List<Item>();
            Collect(f, items);

            f.FormBorderStyle = FormBorderStyle.None;
            f.Region = null;                     // purane rounded corners hata do
            f.StartPosition = FormStartPosition.Manual;
            f.Bounds = Screen.PrimaryScreen.WorkingArea;

            DoScale(f, design, items);
            f.Resize += (s, e) => DoScale(f, design, items);
            f.WindowState = FormWindowState.Maximized;
        }

        static void Collect(Control parent, List<Item> list)
        {
            foreach (Control c in parent.Controls)
            {
                var it = new Item { C = c, B = c.Bounds, F = c.Font };
                var g = c as DataGridView;
                if (g != null)
                {
                    it.RowH = g.RowTemplate.Height;
                    it.HeadH = g.ColumnHeadersHeight;
                    it.CellF = g.DefaultCellStyle.Font;
                    it.HeadF = g.ColumnHeadersDefaultCellStyle.Font;
                }
                list.Add(it);

                if (g != null)
                {
                    // grid ke andar sirf hamare apne labels (jaise "No data found")
                    foreach (Control ch in g.Controls)
                        if (ch is Label)
                            list.Add(new Item { C = ch, B = ch.Bounds, F = ch.Font });
                }
                else Collect(c, list);
            }
        }

        static Font Scaled(Font f, float k)
        {
            return new Font(f.FontFamily, f.SizeInPoints * k, f.Style, GraphicsUnit.Point);
        }

        static void DoScale(Form f, Size design, List<Item> items)
        {
            if (f.WindowState == FormWindowState.Minimized) return;
            if (f.ClientSize.Width < 200 || f.ClientSize.Height < 200) return;

            float sx = f.ClientSize.Width / (float)design.Width;
            float sy = f.ClientSize.Height / (float)design.Height;
            float s = Math.Min(sx, sy);
            float fs = Math.Max(0.8f, 1f + (s - 1f) * 0.6f);   // font thoda kam scale hota hai

            foreach (var it in items)
            {
                var c = it.C;
                if (c.IsDisposed) continue;

                if (it.F != null) c.Font = Scaled(it.F, fs);

                var o = it.B;
                c.Bounds = new Rectangle(
                    (int)(o.X * sx), (int)(o.Y * sy),
                    (int)(o.Width * sx), (int)(o.Height * sy));

                // rounded input / dropdown ke andar wala TextBox / ComboBox: beech me rakho
                if ((c is TextBox || c is ComboBox) &&
                    (c.Parent is ModernInput || c.Parent is ModernCombo))
                {
                    int left = (int)(o.X * sx);
                    c.Left = left;
                    c.Width = Math.Max(20, c.Parent.Width - 2 * left);
                    c.Top = Math.Max(0, (c.Parent.Height - c.Height) / 2);
                }

                var g = c as DataGridView;
                if (g != null)
                {
                    g.ColumnHeadersHeight = Math.Max(20, (int)(it.HeadH * sy));
                    g.RowTemplate.Height = Math.Max(20, (int)(it.RowH * sy));
                    foreach (DataGridViewRow r in g.Rows) r.Height = g.RowTemplate.Height;
                    if (it.CellF != null) g.DefaultCellStyle.Font = Scaled(it.CellF, fs);
                    if (it.HeadF != null) g.ColumnHeadersDefaultCellStyle.Font = Scaled(it.HeadF, fs);
                }
            }
        }
    }
}