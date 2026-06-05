using System.Drawing.Text;

namespace W12_EPS_Battery
{
    public partial class MainForm
    {
        private static readonly Font TabHeaderFont = new Font("Microsoft YaHei UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point);

        private void tabControl1_DrawItem(object? sender, DrawItemEventArgs e)
        {
            TabPage page = tabControl1.TabPages[e.Index];
            Rectangle bounds = e.Bounds;
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color backColor = isSelected ? ContentBackgroundColor : NavigationBackgroundColor;
            Color textColor = PrimaryTextColor;

            using SolidBrush backgroundBrush = new SolidBrush(backColor);
            using SolidBrush textBrush = new SolidBrush(textColor);
            using Pen borderPen = new Pen(BorderColor);
            using StringFormat textFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            e.Graphics.FillRectangle(backgroundBrush, bounds);
            e.Graphics.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            e.Graphics.DrawString(page.Text, TabHeaderFont, textBrush, bounds, textFormat);

            if (isSelected)
            {
                using Pen accentPen = new Pen(BorderColor, 2);
                e.Graphics.DrawLine(accentPen, bounds.Left + 10, bounds.Bottom - 2, bounds.Right - 10, bounds.Bottom - 2);
            }

            e.DrawFocusRectangle();
        }
    }
}
