using System.Drawing.Text;

namespace W12_EPS_Battery
{
    public partial class Form1
    {
        private static readonly Font TabHeaderFont = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);

        private void tabControl1_DrawItem(object? sender, DrawItemEventArgs e)
        {
            TabPage page = tabControl1.TabPages[e.Index];
            Rectangle bounds = e.Bounds;
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color backColor = isSelected ? SystemColors.ControlLightLight : SystemColors.Control;
            Color textColor = SystemColors.ControlText;

            using SolidBrush backgroundBrush = new SolidBrush(backColor);
            using SolidBrush textBrush = new SolidBrush(textColor);
            using StringFormat textFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            e.Graphics.FillRectangle(backgroundBrush, bounds);
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            e.Graphics.DrawString(page.Text, TabHeaderFont, textBrush, bounds, textFormat);

            if (isSelected)
            {
                using Pen accentPen = new Pen(Color.SteelBlue, 2);
                e.Graphics.DrawLine(accentPen, bounds.Left + 10, bounds.Bottom - 2, bounds.Right - 10, bounds.Bottom - 2);
            }

            e.DrawFocusRectangle();
        }
    }
}
