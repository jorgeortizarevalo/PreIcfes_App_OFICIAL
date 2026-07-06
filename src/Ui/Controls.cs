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

// Botón sin estilo personalizado (usa el pintado estándar de WinForms).
public class NeonButton : Button
{
    private Color _accent = Theme.Cyan;
    public Color Accent
    {
        get => _accent;
        set
        {
            _accent = value;
            BackColor = Color.FromArgb(22, value);
            ForeColor = value;
            FlatAppearance.MouseOverBackColor = Color.FromArgb(50, value);
        }
    }

    public int Radius { get; set; } = 12;

    public NeonButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = Theme.FSemi(10.5f);
        Height = 46;
        UseVisualStyleBackColor = false;
        Accent = Theme.Cyan;
    }
}

// Botón de navegación lateral sin estilo personalizado (usa el pintado estándar).
public class NavButton : Button
{
    public Color Accent { get; set; } = Theme.Cyan;

    public NavButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 255, 255, 255);
        BackColor = Color.Transparent;
        ForeColor = Theme.TextDim;
        Cursor = Cursors.Hand;
        Font = Theme.FSemi(11f);
        Height = 48;
        TextAlign = ContentAlignment.MiddleLeft;
        UseVisualStyleBackColor = false;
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
        ClientSize = new Size(440, 210);
        BackColor = Theme.Bg;
        ForeColor = Theme.Text;
        Font = Theme.F(10.5f);

        var lbl = Theme.Lbl(mensaje, Theme.Text, 10.5f);
        lbl.Location = new Point(24, 22);

        _txt = new TextBox { Location = new Point(24, 56), Width = 392 };
        Theme.Style(_txt);

        var ok = new Button { Text = "ACEPTAR", Location = new Point(24, 120), Width = 190, Height = 38, DialogResult = DialogResult.OK, FlatStyle = FlatStyle.Flat, BackColor = Theme.Cyan, ForeColor = Theme.Bg, Font = Theme.FSemi(10.5f), Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
        var cancel = new Button { Text = "CANCELAR", Location = new Point(226, 120), Width = 190, Height = 38, DialogResult = DialogResult.Cancel, FlatStyle = FlatStyle.Flat, BackColor = Theme.Field, ForeColor = Theme.TextDim, Font = Theme.FSemi(10.5f), Cursor = Cursors.Hand, UseVisualStyleBackColor = false };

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
