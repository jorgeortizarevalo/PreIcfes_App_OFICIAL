namespace MiAppEscritorio.Ui;

public class PreviewForm : Form
{
    public PreviewForm()
    {
        Text = "Previsualización del Horario";
        Size = new Size(1080, 680);
        MinimumSize = new Size(760, 480);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.Bg;
        ForeColor = Theme.Text;
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Padding = new Padding(24)
        };

        void AddGrado(string grado, string titulo)
        {
            var salones = DataManager.Data.Salones
                .Where(s => s.Grado == grado).OrderBy(s => s.Nombre).ToList();
            if (salones.Count == 0) return;

            var lbl = Theme.Lbl(titulo, Theme.Cyan, 14f, FontStyle.Bold);
            lbl.Margin = new Padding(0, 10, 0, 8);
            flow.Controls.Add(lbl);
            var grid = CrearGrid(salones, grado);
            flow.Controls.Add(grid);
        }

        AddGrado("10", "GRADO DÉCIMO (10°)");
        AddGrado("11", "GRADO ONCE (11°)");

        // Los grids se estiran con la ventana.
        flow.Resize += (_, _) =>
        {
            foreach (Control c in flow.Controls)
                if (c is DataGridView)
                    c.Width = Math.Max(600, flow.ClientSize.Width - 50);
        };

        Controls.Add(flow);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
        => Theme.PaintAppBackground(e.Graphics, ClientRectangle);

    private DataGridView CrearGrid(List<Salon> salones, string grado)
    {
        var grid = new DataGridView
        {
            BackgroundColor = Theme.Field,
            BorderStyle = BorderStyle.None,
            GridColor = Color.FromArgb(48, 56, 84),
            AllowUserToAddRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.CellSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            EnableHeadersVisualStyles = false,
            Width = 960,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Theme.Field,
                ForeColor = Theme.Text,
                SelectionBackColor = Color.FromArgb(50, Theme.Cyan),
                SelectionForeColor = Theme.Text,
                WrapMode = DataGridViewTriState.True,
                Font = Theme.F(10f),
                Padding = new Padding(4)
            },
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(30, 37, 62),
                ForeColor = Theme.Cyan,
                Font = Theme.FSemi(10f),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(6)
            }
        };

        var bloques = Engine.ObtenerBloquesPorDefecto(grado);
        grid.Columns.Add("Salon", "Salón");
        foreach (var (ini, fin) in bloques)
            grid.Columns.Add($"B_{ini.Ticks}", $"{ini:hh\\:mm} - {fin:hh\\:mm}");

        var clases = DataManager.SesionActual?.Clases ?? new List<Clase>();
        foreach (var salon in salones)
        {
            var fila = new object[bloques.Count + 1];
            fila[0] = salon.Nombre;
            for (int i = 0; i < bloques.Count; i++)
            {
                var (ini, fin) = bloques[i];
                var clase = clases.FirstOrDefault(c => c.SalonId == salon.Id && c.HoraInicio == ini && c.HoraFin == fin);
                if (clase != null)
                {
                    var profe = DataManager.Data.Profesores.FirstOrDefault(p => p.Id == clase.ProfesorId)?.Nombre ?? "";
                    var mat = DataManager.Data.Materias.FirstOrDefault(m => m.Id == clase.MateriaId)?.Nombre ?? "";
                    fila[i + 1] = mat + "\n" + profe;
                }
                else fila[i + 1] = "---";
            }
            grid.Rows.Add(fila);
        }

        grid.Height = grid.ColumnHeadersHeight + grid.Rows.Count * 52 + 8;
        grid.ClearSelection();
        return grid;
    }
}
