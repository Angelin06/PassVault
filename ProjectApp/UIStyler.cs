using System.Windows.Forms;

namespace ProjectApp
{
    public static class UIStyler
    {
        public static void ApplyNeonToForm(Form form)
        {
            // Example: Set a neon-like background color
            form.BackColor = System.Drawing.Color.FromArgb(30, 30, 60);
            // You can add more styling logic here as needed
        }
    }
}