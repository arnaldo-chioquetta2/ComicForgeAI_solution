using System;
using System.Windows.Forms;

namespace ComicForgeAI.Helpers
{
    public static class UiThreadHelper
    {
        public static void InvokeIfRequired(Control control, Action action)
        {
            if (control.InvokeRequired) control.Invoke(action); else action();
        }
    }
}
