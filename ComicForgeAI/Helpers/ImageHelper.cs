using System.Drawing;
using System.IO;

namespace ComicForgeAI.Helpers
{
    public static class ImageHelper
    {
        public static Image LoadUnlocked(string path)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (var img = Image.FromStream(fs))
                return new Bitmap(img);
        }
    }
}
