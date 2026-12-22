using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HostelManagement
{
    // Database helper: every form uses these 3 methods
    public static class Db
    {
        public static string ConnStr =
            @"Server=.\SQLEXPRESS;Database=HostelDB;Integrated Security=True;TrustServerCertificate=True;";

        // SELECT -> returns a table
        public static DataTable GetTable(string sql, params SqlParameter[] p)
        {
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(p);
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        // INSERT / UPDATE / DELETE -> returns number of rows changed
        public static int Execute(string sql, params SqlParameter[] p)
        {
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(p);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Single value (e.g. COUNT)
        public static object Scalar(string sql, params SqlParameter[] p)
        {
            using (var con = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(p);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }
    }

    // Small helpers to build controls in code
    public static class UI
    {
        public static TextBox Field(Control parent, string label, int x, int y)
        {
            parent.Controls.Add(new Label { Text = label, Left = x, Top = y + 3, Width = 90 });
            var t = new TextBox { Left = x + 95, Top = y, Width = 160 };
            parent.Controls.Add(t);
            return t;
        }

        public static ComboBox Combo(Control parent, string label, int x, int y, params string[] items)
        {
            parent.Controls.Add(new Label { Text = label, Left = x, Top = y + 3, Width = 90 });
            var c = new ComboBox { Left = x + 95, Top = y, Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            c.Items.AddRange(items);
            parent.Controls.Add(c);
            return c;
        }

        public static Button Btn(Control parent, string text, int x, int y, EventHandler click, int w = 90)
        {
            var b = new Button { Text = text, Left = x, Top = y, Width = w, Height = 30 };
            b.Click += click;
            parent.Controls.Add(b);
            return b;
        }

        public static DataGridView Grid(Form parent, int top)
        {
            var g = new DataGridView
            {
                Left = 10,
                Top = top,
                Width = parent.ClientSize.Width - 20,
                Height = parent.ClientSize.Height - top - 10,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            parent.Controls.Add(g);
            return g;
        }
    }
}  