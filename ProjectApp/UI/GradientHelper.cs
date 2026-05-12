using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace ProjectApp
{
    public static class GradientHelper
    {
        public static void ApplyFormGradient(Form form, Color topColor, Color bottomColor)
        {
            if (form == null) return;

            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(form, true, null);

            form.Paint += (s, e) =>
            {
                var rect = form.ClientRectangle;
                if (rect.Width <= 0 || rect.Height <= 0) return;

                using (var brush = new LinearGradientBrush(rect, topColor, bottomColor, LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            };

            form.Resize += (s, e) => form.Invalidate();
            form.Invalidate();
        }

        // 🔥 Neon Button Styling
        public static void ApplyNeonButtonStyle(Form form)
        {
            Color neonGreen = Color.FromArgb(57, 255, 20);
            Color darkNeon = Color.FromArgb(10, 40, 20);

            StyleControls(form, neonGreen, darkNeon);
        }

        private static void StyleControls(Control parent, Color neonGreen, Color darkNeon)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = darkNeon;
                    btn.ForeColor = neonGreen;
                    btn.FlatAppearance.BorderColor = neonGreen;
                    btn.FlatAppearance.BorderSize = 1;
                }

                if (c.HasChildren)
                    StyleControls(c, neonGreen, darkNeon);
            }
        }
    }
}