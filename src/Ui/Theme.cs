using System.Drawing.Drawing2D;

namespace MiAppEscritorio.Ui;

// Paleta y helpers del tema "Cyber-Mac": fondo oscuro profundo, paneles glass y acentos neón.
public static class Theme
{
    public static readonly Color Bg = Color.FromArgb(8, 10, 18);
    public static readonly Color BgTop = Color.FromArgb(17, 21, 38);
    public static readonly Color Glass = Color.FromArgb(16, 255, 255, 255);
    public static readonly Color GlassBorder = Color.FromArgb(42, 255, 255, 255);
    public static readonly Color GlassHover = Color.FromArgb(28, 255, 255, 255);
    public static readonly Color Cyan = Color.FromArgb(0, 243, 255);
    public static readonly Color Magenta = Color.FromArgb(255, 60, 220);
    public static readonly Color Violet = Color.FromArgb(140, 90, 255);
    public static readonly Color Green = Color.FromArgb(80, 250, 160);
    public static readonly Color Orange = Color.FromArgb(255, 170, 60);
    public static readonly Color Red = Color.FromArgb(255, 95, 110);
    public static readonly Color Text = Color.FromArgb(240, 243, 250);
    public static readonly Color TextDim = Color.FromArgb(150, 158, 178);
    public static readonly Color Field = Color.FromArgb(24, 29, 48);

    public static Font F(float size, FontStyle style = FontStyle.Regular) => new("Segoe UI", size, style);
    public static Font FSemi(float size) => new("Segoe UI Semibold", size);

    public static GraphicsPath Rounded(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        if (r.Width < d || r.Height < d) { path.AddRectangle(r); return path; }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // Fondo de la ventana: degradado vertical + halos neón difusos en las esquinas.
    public static void PaintAppBackground(Graphics g, Rectangle bounds)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var lg = new LinearGradientBrush(bounds, BgTop, Bg, 90f))
            g.FillRectangle(lg, bounds);
        PaintGlow(g, new Point(bounds.Width, 0), (int)(bounds.Width * 0.75), Color.FromArgb(26, Cyan));
        PaintGlow(g, new Point(0, bounds.Height), (int)(bounds.Width * 0.65), Color.FromArgb(20, Violet));
        PaintGlow(g, new Point(bounds.Width / 3, bounds.Height), (int)(bounds.Width * 0.4), Color.FromArgb(12, Magenta));
    }

    // Reconstruye el fondo REAL que hay detrás de un control (degradado de la ventana
    // + las tarjetas glass que lo contengan). Se usa en OnPaintBackground de los
    // controles con dibujado propio para evitar el "fantasma" que deja la transparencia
    // anidada de WinForms al repintar (hover / cambio de página).
    public static void PaintControlBackground(Control c, Graphics g)
    {
        // Fondo sólido base: limpia cualquier residuo de pintadas anteriores
        using (var b = new SolidBrush(Bg))
            g.FillRectangle(b, c.ClientRectangle);

        var form = c.FindForm();
        if (form == null || c.Width <= 0 || c.Height <= 0)
            return;

        // 1) Degradado + halos de la ventana, trasladados a la posición del control.
        Point origen = form.PointToClient(c.PointToScreen(Point.Empty));
        var st = g.Save();
        g.TranslateTransform(-origen.X, -origen.Y);
        PaintAppBackground(g, form.ClientRectangle);
        g.Restore(st);

        // 2) Superficie de cada GlassCard contenedora (de la más externa a la interna).
        var cards = new List<GlassCard>();
        for (var a = c.Parent; a != null; a = a.Parent)
            if (a is GlassCard gc) cards.Add(gc);
        cards.Reverse();
        foreach (var card in cards)
        {
            Point co = card.PointToClient(c.PointToScreen(Point.Empty));
            var st2 = g.Save();
            g.TranslateTransform(-co.X, -co.Y);
            card.PaintSurface(g, new Rectangle(0, 0, card.Width, card.Height));
            g.Restore(st2);
        }
    }

    // Activa DoubleBuffered (propiedad protegida) en todos los paneles contenedores
    // del árbol para eliminar el parpadeo al repintar hover / cambio de página.
    public static void DoubleBuffer(Control raiz)
    {
        var prop = typeof(Control).GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (prop == null) return;
        void Aplicar(Control c)
        {
            if (c is Panel or TableLayoutPanel or FlowLayoutPanel)
                prop.SetValue(c, true);
            foreach (Control h in c.Controls) Aplicar(h);
        }
        Aplicar(raiz);
    }

    // Carga (una sola vez) el logo de la empresa embebido en el ejecutable.
    private static Image _logo;
    private static bool _logoTried;
    public static Image Logo()
    {
        if (_logoTried) return _logo;
        _logoTried = true;
        try
        {
            var asm = System.Reflection.Assembly.GetExecutingAssembly();
            using var s = asm.GetManifestResourceStream("logo.jpg");
            if (s != null) _logo = Image.FromStream(s);
        }
        catch { _logo = null; }
        return _logo;
    }

    private static void PaintGlow(Graphics g, Point center, int radius, Color color)
    {
        if (radius <= 0) return;
        using var path = new GraphicsPath();
        path.AddEllipse(center.X - radius, center.Y - radius, radius * 2, radius * 2);
        using var pgb = new PathGradientBrush(path)
        {
            CenterColor = color,
            SurroundColors = new[] { Color.Transparent },
            CenterPoint = center
        };
        g.FillPath(pgb, path);
    }

    public static void Style(Control c)
    {
        switch (c)
        {
            case ComboBox cb:
                cb.BackColor = Field; cb.ForeColor = Text; cb.FlatStyle = FlatStyle.Flat;
                cb.Font = F(11f);
                break;
            case TextBox tb:
                tb.BackColor = Field; tb.ForeColor = Text; tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font = F(11f);
                break;
            case CheckedListBox clb:
                clb.BackColor = Field; clb.ForeColor = Text; clb.BorderStyle = BorderStyle.None;
                clb.CheckOnClick = true; clb.Font = F(10.5f);
                break;
            case ListBox lb:
                lb.BackColor = Field; lb.ForeColor = Text; lb.BorderStyle = BorderStyle.None;
                lb.Font = F(11f);
                break;
            case NumericUpDown nud:
                nud.BackColor = Field; nud.ForeColor = Text; nud.BorderStyle = BorderStyle.FixedSingle;
                nud.Font = F(11f);
                break;
            case DateTimePicker dtp:
                dtp.Format = DateTimePickerFormat.Time; dtp.ShowUpDown = true;
                dtp.CalendarMonthBackground = Field; dtp.Font = F(11f);
                break;
        }
    }

    public static Label Lbl(string text, Color? color = null, float size = 10f, FontStyle style = FontStyle.Regular)
        => new()
        {
            Text = text,
            ForeColor = color ?? TextDim,
            Font = F(size, style),
            AutoSize = true,
            BackColor = Color.Transparent
        };
}
