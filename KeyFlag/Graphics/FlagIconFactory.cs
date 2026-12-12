using KeyFlag.Core;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace KeyFlag.Graphics;

/// <summary>Creates small tray icons locally; returned Icon owns its native handle.</summary>
public static class FlagIconFactory
{
    private const int Size = 32;

    public static Icon Create(KeyboardLayoutInfo layout)
    {
        using var bitmap = new Bitmap(Size, Size, PixelFormat.Format32bppArgb);
        using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);
            var bounds = new Rectangle(1, 3, 30, 26);
            using var path = RoundedRectangle(bounds, 3);
            graphics.SetClip(path);

            if (layout.CountryCode == "GR")
                DrawGreece(graphics, bounds);
            else if (layout.CountryCode == "US")
                DrawUnitedStates(graphics, bounds);
            else
                DrawUnknown(graphics, bounds);

            graphics.ResetClip();
            using var outline = new Pen(Color.FromArgb(150, Color.Black), 1);
            graphics.DrawPath(outline, path);
        }

        var handle = bitmap.GetHicon();
        try
        {
            using var borrowed = Icon.FromHandle(handle);
            return (Icon)borrowed.Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    private static void DrawGreece(System.Drawing.Graphics g, Rectangle r)
    {
        using var blue = new SolidBrush(Color.FromArgb(13, 94, 175));
        using var white = new SolidBrush(Color.White);
        g.FillRectangle(blue, r);
        var stripeHeight = r.Height / 9f;
        for (var i = 1; i < 9; i += 2)
            g.FillRectangle(white, r.X, r.Y + i * stripeHeight, r.Width, stripeHeight);
        var canton = new RectangleF(r.X, r.Y, r.Height * 5f / 9f, r.Height * 5f / 9f);
        g.FillRectangle(blue, canton);
        var cross = canton.Width / 5f;
        g.FillRectangle(white, canton.X + 2 * cross, canton.Y, cross, canton.Height);
        g.FillRectangle(white, canton.X, canton.Y + 2 * cross, canton.Width, cross);
    }

    private static void DrawUnitedStates(System.Drawing.Graphics g, Rectangle r)
    {
        using var red = new SolidBrush(Color.FromArgb(190, 30, 45));
        using var white = new SolidBrush(Color.White);
        var stripe = r.Height / 13f;
        for (var i = 0; i < 13; i++)
            g.FillRectangle(i % 2 == 0 ? red : white, r.X, r.Y + i * stripe, r.Width, stripe + 1);
        var canton = new RectangleF(r.X, r.Y, r.Width * 0.48f, stripe * 7);
        using var blue = new SolidBrush(Color.FromArgb(25, 45, 95));
        g.FillRectangle(blue, canton);
        using var stars = new SolidBrush(Color.White);
        for (var row = 0; row < 5; row++)
            for (var col = 0; col < 6; col++)
                g.FillEllipse(stars, canton.X + 2 + col * 1.65f + (row % 2 == 1 ? 0.8f : 0), canton.Y + 2 + row * 2.25f, 0.85f, 0.85f);
    }

    private static void DrawUnknown(System.Drawing.Graphics g, Rectangle r)
    {
        using var bg = new SolidBrush(Color.FromArgb(70, 85, 100));
        using var fg = new SolidBrush(Color.White);
        g.FillRectangle(bg, r);
        using var font = new Font("Segoe UI", 11, FontStyle.Bold, GraphicsUnit.Pixel);
        var text = "?";
        var size = g.MeasureString(text, font);
        g.DrawString(text, font, fg, r.X + (r.Width - size.Width) / 2, r.Y + (r.Height - size.Height) / 2);
    }

    private static GraphicsPath RoundedRectangle(Rectangle r, int radius)
    {
        var d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr hIcon);
}
