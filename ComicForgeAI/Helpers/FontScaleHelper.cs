using System.Drawing;
using System.Windows.Forms;

namespace ComicForgeAI.Helpers
{
    public static class FontScaleHelper
    {
        public const float DefaultScale = 1.1f;

        public static void Apply(Control root, float scale = DefaultScale)
        {
            if (root == null) return;
            ApplyRecursive(root, scale);
        }

        private static void ApplyRecursive(Control control, float scale)
        {
            if (control.Font != null)
                control.Font = new Font(control.Font.FontFamily, control.Font.Size * scale, control.Font.Style);

            foreach (Control child in control.Controls)
                ApplyRecursive(child, scale);
        }
    }
}
