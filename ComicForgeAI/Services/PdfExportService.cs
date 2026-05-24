using System.IO;
using ComicForgeAI.Models;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace ComicForgeAI.Services
{
    public class PdfExportService
    {
        public void ExportComicToPdf(ComicProject project, string outputPath, PdfExportOptions options)
        {
            var doc = new PdfDocument();
            var cover = doc.AddPage(); cover.Size = PdfSharp.PageSize.A4; cover.Orientation = options.Landscape ? PdfSharp.PageOrientation.Landscape : PdfSharp.PageOrientation.Portrait;
            using (var g = XGraphics.FromPdfPage(cover)) g.DrawString(project.ProjectName, new XFont("Arial", 26, XFontStyle.Bold), XBrushes.Black, new XRect(40, 120, cover.Width - 80, 60), XStringFormats.Center);
            foreach (var pageModel in project.Pages)
            {
                var page = doc.AddPage(); page.Size = PdfSharp.PageSize.A4; page.Orientation = cover.Orientation;
                using (var g = XGraphics.FromPdfPage(page))
                {
                    var y = options.MarginTop;
                    foreach (var panel in pageModel.Panels)
                    {
                        var h = 170; var w = page.Width.Point - options.MarginLeft - options.MarginRight;
                        var img = string.IsNullOrWhiteSpace(panel.FinalImagePath) ? panel.RenderedImagePath : panel.FinalImagePath;
                        g.DrawRectangle(XPens.Black, options.MarginLeft, y, w, h);
                        if (!string.IsNullOrWhiteSpace(img) && File.Exists(img))
                        {
                            using (var xi = XImage.FromFile(img)) g.DrawImage(xi, options.MarginLeft + 2, y + 2, w - 4, h - 4);
                        }
                        else g.DrawString("Imagem não associada ao quadro.", new XFont("Arial", 12), XBrushes.Gray, new XRect(options.MarginLeft, y + 65, w, 20), XStringFormats.Center);
                        y += h + 8;
                        if (options.IncludeDialogueText)
                        {
                            g.DrawString(panel.Dialogue + " " + panel.Narration, new XFont("Arial", 9), XBrushes.Black, new XRect(options.MarginLeft, y, w, 35), XStringFormats.TopLeft);
                            y += 42;
                        }
                    }
                    if (options.IncludePageNumbers) g.DrawString("Página " + pageModel.PageNumber, new XFont("Arial", 9), XBrushes.Black, new XRect(0, page.Height - 30, page.Width, 20), XStringFormats.Center);
                }
            }
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)); doc.Save(outputPath);
        }
    }
}
