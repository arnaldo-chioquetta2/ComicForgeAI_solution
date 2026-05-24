using System.Windows.Forms;
using ComicForgeAI.Helpers;

namespace ComicForgeAI.Forms
{
    public class SimpleDataFormBase : Form
    {
        private bool _fontScaled;
        protected DataGridView Grid;
        protected TextBox TextArea;
        protected PictureBox Picture;
        protected Button PrimaryButton;

        protected void BuildTextForm(string title, string buttonText)
        {
            Text = title; Width = 900; Height = 600; StartPosition = FormStartPosition.CenterParent;
            TextArea = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical };
            PrimaryButton = new Button { Dock = DockStyle.Top, Height = 34, Text = buttonText };
            Controls.Add(TextArea); Controls.Add(PrimaryButton);
        }

        protected void BuildGridForm(string title, string[] columns)
        {
            Text = title; Width = 1000; Height = 620; StartPosition = FormStartPosition.CenterParent;
            Grid = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = true, AllowUserToDeleteRows = true };
            foreach (var c in columns) Grid.Columns.Add(c, c);
            Controls.Add(Grid);
        }

        protected void BuildImageForm(string title)
        {
            Text = title; Width = 1000; Height = 650; StartPosition = FormStartPosition.CenterParent;
            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 420 };
            Picture = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
            TextArea = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical };
            PrimaryButton = new Button { Dock = DockStyle.Top, Height = 34, Text = "Executar" };
            split.Panel1.Controls.Add(Picture); split.Panel2.Controls.Add(TextArea); split.Panel2.Controls.Add(PrimaryButton);
            Controls.Add(split);
        }

        protected override void OnShown(System.EventArgs e)
        {
            if (!_fontScaled)
            {
                FontScaleHelper.Apply(this);
                _fontScaled = true;
            }
            base.OnShown(e);
        }
    }
}
