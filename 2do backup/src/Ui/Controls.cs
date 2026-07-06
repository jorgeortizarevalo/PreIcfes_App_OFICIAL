using System.Drawing.Drawing2D;

namespace MiAppEscritorio.Ui;

// Tarjeta glassmorphism: relleno translúcido, borde sutil y esquinas redondeadas.
public class GlassCard : Panel
{
    public int Radius { get; set; } = 18;

    public GlassCard()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    // La simulación de transparencia de WinForms se corrompe con contenedores
    // transparentes anidados (deja el búfer sucio y el texto de los hijos se acumula).
    // Reconstruir aquí el fondo real elimina ese "fantasma" en las etiquetas de la tarjeta.
    protected override void OnPaintBackground(PaintEventArgs e)
        => Theme.PaintControlBackground(this, e.Graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        PaintSurface(e.Graphics, new Rectangle(0, 0, Width, Height));
        base.OnPaint(e);
    }

    // Dibuja la superficie glass (relleno + brillo + borde) en las coordenadas dadas.
    // Público para que los controles hijos puedan reconstruir su fondo sin fantasmas.
    public void PaintSurface(Graphics g, Rectangle bounds)
    {
        if (bounds.Width <= 1 || bounds.Height <= 1) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
        using var path = Theme.Rounded(r, Radius);
        using (var fill = new SolidBrush(Theme.Glass)) g.FillPath(fill, path);
        // Brillo superior: simula el reflejo de vidrio de macOS.
        var shine = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, Math.Max(Radius * 2, bounds.Height / 5));
        using (var shinePath = Theme.Rounded(shine, Radius))
        using (var lg = new LinearGradientBrush(shine, Color.FromArgb(18, 255, 255, 255), Color.Transparent, 90f))
            g.FillPath(lg, shinePath);
        using var pen = new Pen(Theme.GlassBorder);
        g.DrawPath(pen, path);
    }
}

// Botón neón redondeado con glow al pasar el mouse.
public class NeonButton : Button
{
    private bool _hover;
    public Color Accent { get; set; } = Theme.Cyan;
    public int Radius { get; set; } = 12;
    public bool Filled { get; set; }

    public NeonButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Font = Theme.FSemi(10.5f);
        Height = 46;
        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
        Click += (_, _) => Invalidate();
    }

    // Reconstruye el fondo real (degradado + glass) en cada repintado para evitar
    // que quede el "fantasma" del contenido anterior bajo el botón.
    protected override void OnPaintBackground(PaintEventArgs e)
        => Theme.PaintControlBackground(this, e.Graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var r = new Rectangle(2, 2, Width - 5, Height - 5);
        using var path = Theme.Rounded(r, Radius);

        bool lit = _hover || Filled;
        if (lit)
        {
            using var glow = new Pen(Color.FromArgb(70, Accent), 5f);
            g.DrawPath(glow, path);
            using var lg = new LinearGradientBrush(r, Color.FromArgb(235, Accent),
                Color.FromArgb(235, ControlPaint.Dark(Accent, 0.05f)), 35f);
            g.FillPath(lg, path);
        }
        else
        {
            using var fill = new SolidBrush(Color.FromArgb(22, Accent));
            g.FillPath(fill, path);
        }
        using var border = new Pen(Color.FromArgb(lit ? 255 : 170, Accent), 1.4f);
        g.DrawPath(border, path);

        var textColor = lit ? Theme.Bg : Accent;
        TextRenderer.DrawText(g, Text, Font, r, textColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

// Botón de navegación lateral (estilo sidebar de macOS).
public class NavButton : Button
{
    private bool _hover;
    public bool Active { get; set; }
    public Color Accent { get; set; } = Theme.Cyan;

    public NavButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Font = Theme.FSemi(11f);
        Height = 48;
        TextAlign = ContentAlignment.MiddleLeft;
        MouseEnter += (_, _) => { _hover = true; Invalidate(); };
        MouseLeave += (_, _) => { _hover = false; Invalidate(); };
        Click += (_, _) => Invalidate();
    }

    // Reconstruye el fondo real (degradado + glass) en cada repintado para evitar
    // que quede el "fantasma" del contenido anterior bajo el botón.
    protected override void OnPaintBackground(PaintEventArgs e)
        => Theme.PaintControlBackground(this, e.Graphics);

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(4, 3, Width - 9, Height - 7);
        using var path = Theme.Rounded(r, 12);

        if (Active)
        {
            using var fill = new SolidBrush(Color.FromArgb(34, Accent));
            g.FillPath(fill, path);
            using var pen = new Pen(Color.FromArgb(120, Accent), 1.2f);
            g.DrawPath(pen, path);
            using var bar = new SolidBrush(Accent);
            g.FillRectangle(bar, new Rectangle(r.X + 4, r.Y + r.Height / 4, 3, r.Height / 2));
        }
        else if (_hover)
        {
            using var fill = new SolidBrush(Theme.GlassHover);
            g.FillPath(fill, path);
        }

        var textRect = new Rectangle(r.X + 20, r.Y, r.Width - 24, r.Height);
        TextRenderer.DrawText(g, Text, Font, textRect,
            Active ? Accent : (_hover ? Theme.Text : Theme.TextDim),
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

// Diálogo de entrada de texto con el mismo tema (reemplaza al InputBox de VisualBasic).
public class InputDialog : Form
{
    private readonly TextBox _txt;

    public string Value => _txt.Text;

    public InputDialog(string titulo, string mensaje, string valorInicial = "")
    {
        Text = titulo;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(420, 170);
        BackColor = Theme.Bg;
        ForeColor = Theme.Text;
        Font = Theme.F(10.5f);

        var lbl = Theme.Lbl(mensaje, Theme.Text, 10.5f);
        lbl.Location = new Point(24, 22);

        _txt = new TextBox { Location = new Point(24, 56), Width = 372 };
        Theme.Style(_txt);

        var ok = new NeonButton { Text = "ACEPTAR", Location = new Point(24, 102), Width = 180, DialogResult = DialogResult.OK };
        var cancel = new NeonButton { Text = "CANCELAR", Location = new Point(216, 102), Width = 180, Accent = Theme.TextDim, DialogResult = DialogResult.Cancel };

        Controls.AddRange(new Control[] { lbl, _txt, ok, cancel });
        AcceptButton = ok;
        CancelButton = cancel;
    }

    public static string Pedir(IWin32Window owner, string titulo, string mensaje, string valorInicial = "")
    {
        using var d = new InputDialog(titulo, mensaje, valorInicial);
        d._txt.Text = valorInicial;
        d._txt.SelectAll();
        return d.ShowDialog(owner) == DialogResult.OK ? d.Value : null;
    }
}
